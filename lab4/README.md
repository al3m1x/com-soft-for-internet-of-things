# Lab 4: Multicast communication over IPv6 (exercise 5)

Several Raspberry Pi devices join one IPv6 multicast group. Every device announces its student number, host
name and a timestamp to the group every 2 seconds, and prints every announcement it receives with the
sender's address. C# (.NET 10), following the lab instructions (`OK-lab5`).

```
Sent to [ff12::1:8765%2]:40765: 198765@pi1 2026-12-21 20:28:05
Received from [fe80::...%2]:40765: 198765@pi2 2026-12-21 20:28:05
```

What the program does:

1. Creates an IPv6 UDP socket, enables `ReuseAddress` and binds `[::]:port`.
2. Sets the outgoing multicast interface and joins the group on that interface (`JoinMulticastGroup`).
3. Sends the announcement in a background task every 2 seconds, while the main loop receives.
4. On Ctrl+C, leaves the group (`DropMulticastGroup`) and exits.

## Group and port

Both come from `INDEX` at the top of `Program.cs`. Set it (and the header comment) to your student number.

- port: `40000 + last 3 digits`, e.g. `198765` → `40765`
- group: `ff12::1:<last 4 digits>%<interface>`, e.g. `ff12::1:8765%eth0`

`ff12` is a private (transient) group with link scope, so the datagrams stay in the lab network segment.
IPv6 multicast addresses need the interface (`%eth0`), otherwise the system does not know where to send them.

## Run on the Raspberry Pi

From the `lab4` folder of this repository, copy the project to your own folder on every device you use
(replace `s123456` with your number and `N` with the device number):

```bash
ssh student@10.1.51.N mkdir -p s123456/lab4
scp Program.cs lab4.csproj student@10.1.51.N:/home/student/s123456/lab4/
```

Then log in to each device (`ssh student@10.1.51.N`; `dotnet --version` should show 10.x) and run:

```bash
cd ~/s123456/lab4
dotnet run -- eth0
```

The argument is the network interface (default `eth0`; check with `ip -6 addr`). An optional second argument
replaces the announced text, e.g. `dotnet run -- eth0 "198765 Juliusz"`.

Each device prints its own announcements too, because multicast loopback is on by default. Stop with Ctrl+C.
For the report, take a screenshot of the consoles.

## Run locally (Windows / Linux)

The same code runs on a PC with the .NET 10 SDK. With an older SDK, change `net10.0` to your version (e.g.
`net9.0`) in `lab4.csproj`, but do not commit that. On Windows the interface is given by number, not name;
`1` is loopback, the others are listed by `Get-NetIPInterface -AddressFamily IPv6`. In the `lab4` folder,
in two terminals:

```bash
dotnet build
dotnet run --no-build -- 1 member-A
dotnet run --no-build -- 1 member-B
```

## Notes

- With a link-scope group, Linux usually picks the link-local source address (`fe80::…`), so that is the
  sender address shown.
- The receive timeout (1 s) lets the loop check whether Ctrl+C was pressed.
- Tested locally on Windows with the .NET 9 SDK, two instances on the loopback interface (`dotnet run -- 1`):
  each received both announcements. Not yet run on the Raspberry Pi devices.
