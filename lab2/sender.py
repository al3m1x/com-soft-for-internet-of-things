import socket
import sys

GROUP = "239.254.1.2"
message = sys.argv[1] if len(sys.argv) > 1 else "hello"
PORT = int(sys.argv[2]) if len(sys.argv) > 2 else 5002

sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
sock.setsockopt(socket.IPPROTO_IP, socket.IP_MULTICAST_TTL, 1)
sock.settimeout(2)
sock.sendto(message.encode(), (GROUP, PORT))
print(f"Sent to {GROUP}:{PORT}: {message!r}")

try:
    while True:
        reply, addr = sock.recvfrom(65535)
        print(f"Reply from {addr}: {reply.decode()!r}")
except socket.timeout:
    pass
sock.close()
