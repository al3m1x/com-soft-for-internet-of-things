import socket
import struct
import sys

GROUP = "239.254.1.2"
PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 5002

sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
sock.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
sock.bind(("", PORT))

mreq = struct.pack("4s4s", socket.inet_aton(GROUP), socket.inet_aton("0.0.0.0"))
sock.setsockopt(socket.IPPROTO_IP, socket.IP_ADD_MEMBERSHIP, mreq)
print(f"Joined {GROUP}, listening on port {PORT}")

sock.settimeout(1)
try:
    while True:
        try:
            data, addr = sock.recvfrom(65535)
        except socket.timeout:
            continue
        print(f"Received from {addr}: {data!r}")
        sock.sendto(data, addr)
except KeyboardInterrupt:
    pass

sock.setsockopt(socket.IPPROTO_IP, socket.IP_DROP_MEMBERSHIP, mreq)
sock.close()
print(f"Left {GROUP}")
