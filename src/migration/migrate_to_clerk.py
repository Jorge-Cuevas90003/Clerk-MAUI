import json
import requests
import time
import sqlite3

# ⚠️ REEMPLAZA CON TU CLAVE REAL DE CLERK
CLERK_SECRET_KEY = 'xxxx'
CLERK_URL = 'https://api.clerk.dev/v1/users'

def get_user_metadata_from_db(user_id):
    """Obtiene metadatos adicionales de la base de datos legacy"""
    conn = sqlite3.connect('local_auth.db')
    cursor = conn.cursor()
    
    # Usar nombres de columnas exactos como aparecen en tu DB
    cursor.execute("""
        SELECT "Role", "Department", "EmployeeId" 
        FROM UsersTable 
        WHERE Id = ?
    """, (user_id,))
    
    result = cursor.fetchone()
    conn.close()
    
    if result:
        return {
            "role": result[0] or "User",
            "department": result[1] or "General",
            "employee_id": result[2] or ""
        }
    return {
        "role": "User",
        "department": "General",
        "employee_id": ""
    }

def migrate_user(user_data):
    """Migra un usuario con sus metadatos a Clerk"""
    
    # Obtener metadatos de la DB legacy
    user_id = user_data.get('legacyId', 'unknown')
    metadata = get_user_metadata_from_db(user_id)
    
    payload = {
        'email_address': [user_data['email']],
        'username': user_data['email'].replace('@', '_').replace('.', '_'),
        'first_name': user_data.get('firstName', ''),
        'last_name': user_data.get('lastName', ''),
        'skip_password_requirement': True,
        'skip_password_checks': True,
        # Metadatos públicos accesibles desde el frontend/backend
        'public_metadata': {
            'legacy_user_id': user_id,
            'role': metadata['role'],
            'department': metadata['department'],
            'employee_id': metadata['employee_id'],
            'migration_info': {
                'migrated_at': time.strftime("%Y-%m-%dT%H:%M:%SZ"),
                'source': 'legacy_sqlite_db'
            }
        }
    }
    
    headers = {
        'Authorization': f'Bearer {CLERK_SECRET_KEY}',
        'Content-Type': 'application/json'
    }
    
    try:
        res = requests.post(CLERK_URL, json=payload, headers=headers)
        return res.status_code in [200, 201], res
    except Exception as e:
        return False, str(e)

def main():
    print("🚀 Iniciando migración con METADATOS...\n")
    
    # Cargar usuarios del JSON
    with open('users.json', 'r') as f:
        data = json.load(f)
        users = data['users']
    
    success_count = 0
    failed_count = 0
    
    for idx, user in enumerate(users, 1):
        # Mask email para logs
        email_parts = user['email'].split('@')
        masked_email = f"{email_parts[0][:3]}***@{email_parts[1][:3]}***"
        print(f"[{idx}/{len(users)}] Procesando: {masked_email}")
        
        success, response = migrate_user(user)
        
        if success:
            print(f"    ✅ Usuario creado + metadatos adjuntos")
            success_count += 1
        else:
            error_text = response.text if hasattr(response, 'text') else str(response)
            print(f"    ❌ Error: {error_text[:100]}")
            failed_count += 1
        
        time.sleep(2)
    
    print(f"\n🏁 Resumen:")
    print(f"    ✅ Exitosos: {success_count}")
    print(f"    ❌ Fallidos: {failed_count}")
    print(f"\n⚠️  Recuerda verificar emails manualmente en Clerk Dashboard")

if __name__ == "__main__":
    main()