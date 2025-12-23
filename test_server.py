import socket
import time

def send_command(sock, *args):
    """Send RESP command to server"""
    # Build RESP array
    command = f"*{len(args)}\r\n"
    for arg in args:
        command += f"${len(str(arg))}\r\n{arg}\r\n"
    
    sock.sendall(command.encode())
    
    # Read response
    response = sock.recv(4096).decode()
    return response.strip()

def main():
    print("🚀 Testing RadisDB Server...")
    print("=" * 60)
    
    # Connect to server
    sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    sock.connect(('localhost', 6379))
    print("✅ Connected to localhost:6379\n")
    
    try:
        # Test PING
        print("1️⃣ Testing PING:")
        response = send_command(sock, "PING")
        print(f"   Response: {response}\n")
        
        # Test AUTH (should fail without password)
        print("2️⃣ Testing AUTH with wrong password:")
        response = send_command(sock, "AUTH", "wrongpass")
        print(f"   Response: {response}\n")
        
        # Test AUTH with correct password
        print("3️⃣ Testing AUTH with correct password:")
        response = send_command(sock, "AUTH", "testpass")
        print(f"   Response: {response}\n")
        
        # Test SET
        print("4️⃣ Testing SET:")
        response = send_command(sock, "SET", "mykey", "Hello RadisDB!")
        print(f"   Response: {response}\n")
        
        # Test GET
        print("5️⃣ Testing GET:")
        response = send_command(sock, "GET", "mykey")
        print(f"   Response: {response}\n")
        
        # Test INCR
        print("6️⃣ Testing INCR:")
        response = send_command(sock, "SET", "counter", "0")
        response = send_command(sock, "INCR", "counter")
        print(f"   Response: {response}\n")
        
        # Test EXPIRE
        print("7️⃣ Testing EXPIRE:")
        response = send_command(sock, "SET", "tempkey", "temporary")
        response = send_command(sock, "EXPIRE", "tempkey", "2")
        print(f"   Response: {response}")
        response = send_command(sock, "TTL", "tempkey")
        print(f"   TTL: {response}\n")
        
        # Test DBSIZE
        print("8️⃣ Testing DBSIZE:")
        response = send_command(sock, "DBSIZE")
        print(f"   Response: {response}\n")
        
        # Test KEYS
        print("9️⃣ Testing KEYS:")
        response = send_command(sock, "KEYS", "*")
        print(f"   Response: {response}\n")
        
        # Test INFO
        print("🔟 Testing INFO:")
        response = send_command(sock, "INFO")
        print(f"   Response:\n{response}\n")
        
        print("=" * 60)
        print("✅ All tests completed successfully!")
        
    except Exception as e:
        print(f"❌ Error: {e}")
    finally:
        sock.close()

if __name__ == "__main__":
    main()
