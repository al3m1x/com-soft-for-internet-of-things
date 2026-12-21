# Lab 3: Unicast communication over IPv6 (exercise 4)

TCP and UDP echo between two Raspberry Pi devices over IPv6, in C# (.NET 10), following the lab instructions
(`OK-lab4`). The server replies with the received text plus the sender and receiver addresses and a timestamp:

```
Echo: hello | from [2001:4070:11:204::51:2]:51624 to [2001:4070:11:204::51:1]:40765 | 2026-12-21 20:28:03
```

Both servers use one IPv6 socket with `DualMode = true`, so they also accept IPv4 (shown as `::ffff:a.b.c.d`).

| Mode | What it does |
|---|---|
| `tcp-server` | `TcpListener(IPv6Any)`, accepts clients one at a time, prints the client address, sends the echo |
| `tcp-client <address> [message]` | connects, sends the message, half-closes, prints the echo |
| `udp-server` | binds `[::]`, prints the sender address, sends the echo back; the local (receiver) address comes from `ReceiveMessageFrom` |
| `udp-client <address> [message]` | sends one datagram, prints the echo or "No reply" after 2 seconds |

## Before the lab

Set `INDEX` at the top of `Program.cs` (and the header comment) to your student number. The port is
`40000 + last 3 digits of INDEX`, so it does not clash with other students on the shared devices.

## Run on the Raspberry Pi

Addresses of the devices (from `OK-lab-pi`): `pi1` … `pi7` = `10.1.51.N` (SSH) and `2001:4070:11:204::51:N`
(IPv6). Credentials are given in class.

From the `lab3` folder of this repository, copy the project to your own folder on both devices (replace
`s123456` with your number and `10.1.51.1` with each device's address; repeat for the second device):

```bash
ssh student@10.1.51.1 mkdir -p s123456/lab3
scp Program.cs lab3.csproj student@10.1.51.1:/home/student/s123456/lab3/
```

Then log in to each device (`ssh student@10.1.51.N`) and build there (`dotnet --version` should show 10.x):

```bash
cd ~/s123456/lab3
dotnet build
```

On `pi1` (server), in two SSH sessions:

```bash
dotnet run --no-build -- tcp-server
dotnet run --no-build -- udp-server
```

On `pi2` (client):

```bash
dotnet run --no-build -- tcp-client 2001:4070:11:204::51:1 "hello over TCP"
dotnet run --no-build -- udp-client 2001:4070:11:204::51:1 "hello over UDP"
```

Stop a server with Ctrl+C. For the report, take a screenshot of both consoles.

## Run locally (Windows / Linux)

The same code runs on a PC with the .NET 10 SDK. With an older SDK, change `net10.0` to your version (e.g.
`net9.0`) in `lab3.csproj`, but do not commit that. In the `lab3` folder, in separate terminals:

```bash
dotnet build
dotnet run --no-build -- tcp-server
dotnet run --no-build -- tcp-client ::1 hello
```

## Notes

- TCP is a byte stream: the client shuts down its sending side, the server reads until end of stream and
  replies, so no message length has to be agreed on.
- The TCP and UDP servers can use the same port number: the protocols have separate port spaces.
- `dotnet run --no-build` avoids two runs rebuilding the same folder at the same time.
- Tested locally on Windows with the .NET 9 SDK (`TargetFramework` changed to `net9.0`) over `::1` and
  `127.0.0.1`; not yet on the Raspberry Pi devices.
