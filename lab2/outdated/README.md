# Lab 2: Multicast communication over IPv4

A multicast sender and receiver in Python (standard library only). The sender sends one datagram to the group
`239.254.1.2` (the address used in lecture 4, from the local-scope pool `239.0.0.0/8`); every receiver that
joined the group gets it and sends it back to the sender by unicast, so the sender sees one reply per member.

Multicast works only over UDP. The calls follow the lecture:

| | calls |
|---|---|
| receiver | `socket(AF_INET, SOCK_DGRAM)` → `setsockopt(SO_REUSEADDR)` → `bind` → `setsockopt(IP_ADD_MEMBERSHIP)` → `recvfrom` … → `setsockopt(IP_DROP_MEMBERSHIP)` → `close` |
| sender | `socket(AF_INET, SOCK_DGRAM)` → `setsockopt(IP_MULTICAST_TTL)` → `sendto(group)` |

Only the receiver joins the group; the sender needs neither `bind` nor membership.

## Files

| File | Default |
|---|---|
| `receiver.py [port]` | joins `239.254.1.2`, listens on port `5002`, echoes each datagram to its sender |
| `sender.py [message] [port]` | sends the message to `239.254.1.2:5002`, prints the replies received within 2 seconds |

## Run

Start one or more receivers, each in its own terminal (or on other machines in the same LAN):

```bash
python receiver.py
```

Then send:

```bash
python sender.py hello
```

With two receivers running, the sender prints two replies. Stop a receiver with Ctrl+C; it leaves the group
before exiting.

## Notes

- `IP_ADD_MEMBERSHIP` takes an `ip_mreq` structure: group address + local interface. Python has no such type,
  so it is built with `struct.pack("4s4s", ...)`; interface `0.0.0.0` (`INADDR_ANY`) lets the system choose.
- `SO_REUSEADDR` lets several receivers on one machine bind the same port; each of them gets a copy.
- TTL 1 keeps the datagrams in the local network. Multicast loopback is on by default, so receivers on the
  sending machine get the datagrams too.
- The receiver waits in 1-second steps (`settimeout(1)`) so Ctrl+C works on Windows as well.
- On a machine with several network adapters (VirtualBox, VPN, WSL), the system sends multicast through its
  default one. If receivers on other machines get nothing, check the firewall and that adapter.
