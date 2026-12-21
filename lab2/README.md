# Lab 2: Multicast communication over IPv4

Three hosts in the lab network (`10.1.1.1`, `10.1.1.2`, `10.1.1.3`) join the multicast group `239.0.0.1`
on port `5003`. Each host sends three messages to the group and receives all nine: three from every host,
including its own (multicast loopback is on by default). Python standard library only.

Each script is both sender and receiver, following lecture 4:

`socket(AF_INET, SOCK_DGRAM)` → `setsockopt(SO_REUSEADDR)` → `bind` → `setsockopt(IP_MULTICAST_IF)` →
`setsockopt(IP_ADD_MEMBERSHIP)` → `setsockopt(IP_MULTICAST_TTL)` → `sendto(group)` … `recvfrom` →
`setsockopt(IP_DROP_MEMBERSHIP)` → `close`

## Files

| File | What it does |
|---|---|
| `lab2.py [local_ip]` | sends `SRODEK 1..3` in order, prints the nine received messages as they arrive |
| `lab2v2.py [local_ip]` | sends the messages out of order (2, 1, 3), each prefixed with its number; puts the received ones back in order per sender and prints a 3×3 table |
| `outdated/` | first version: separate `sender.py` / `receiver.py` with unicast echo, not used in the lab |

`local_ip` is this host's address in the lab network, default `10.1.1.2`.

## Run

On each of the three hosts, with its own address:

```bash
python lab2v2.py 10.1.1.1
```

Every script joins the group first and then waits for Enter. Press Enter on each host once all three are
running; messages that arrive before that wait in the socket buffer. Example output of `lab2v2.py` on
`10.1.1.2`:

```
Nadawca 1 (10.1.1.1) wiadomosci: ['SRODEK 1', 'SRODEK 2', 'SRODEK 3']
Nadawca 2 (10.1.1.2) wiadomosci: ['SRODEK 1', 'SRODEK 2', 'SRODEK 3']
Nadawca 3 (10.1.1.3) wiadomosci: ['SRODEK 1', 'SRODEK 2', 'SRODEK 3']
```

(The message text is the same on every host unless you change `messages`.)

## Notes

- `IP_MULTICAST_IF` and the interface field of `ip_mreq` are set to `local_ip`, so sending and joining use the
  lab network adapter even when the machine has others (VirtualBox, VPN, Wi-Fi). Python has no `ip_mreq`
  type, so it is built with `struct.pack("4s4s", group, interface)`.
- TTL 1 keeps the datagrams in the local network.
- Datagrams from addresses outside `HOSTS` are ignored, so another team using the same group and port does not
  break the count. `lab2v2.py` also ignores messages that do not start with a valid number (1–3).
- The sender is identified by its position in `HOSTS`, not by the last digit of its IP.
- The program waits up to 30 seconds for each next datagram, then prints how many of the nine it got.
- On Windows, `recvfrom` on UDP can raise `ConnectionResetError` (10054) after an ICMP "port unreachable";
  the scripts ignore it and keep receiving.
