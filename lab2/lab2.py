import socket
import struct

GROUP = "239.0.0.1"
PORT = 5003
LOCAL_IP = "10.1.1.2"
messages = ["SRODEK 1", "SRODEK 2", "SRODEK 3"]

sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM, socket.IPPROTO_UDP)
sock.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)

sock.bind(("", PORT))

sock.setsockopt(socket.IPPROTO_IP, socket.IP_MULTICAST_IF, socket.inet_aton(LOCAL_IP))

mreq = struct.pack("4s4s", socket.inet_aton(GROUP), socket.inet_aton(LOCAL_IP))
sock.setsockopt(socket.IPPROTO_IP, socket.IP_ADD_MEMBERSHIP, mreq)
sock.setsockopt(socket.IPPROTO_IP, socket.IP_MULTICAST_TTL, 1)

input("Enter when everyone runs app")

for msg in messages:
    sock.sendto(msg.encode(), (GROUP, PORT))
    print(f"Sent to {GROUP}:{PORT}: {msg!r}")

sock.settimeout(5)

try:
    for _ in range(9):
        data, addr = sock.recvfrom(1024)
        print(f"received from {addr[0]}: {data.decode()!r}")
except (socket.timeout, ConnectionResetError):
    print("Timeout")

sock.setsockopt(socket.IPPROTO_IP, socket.IP_DROP_MEMBERSHIP, mreq)
sock.close()