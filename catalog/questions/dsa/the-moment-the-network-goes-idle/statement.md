The network has `n` servers numbered `0` to `n - 1`. Each entry `edges[i]` is `[u, v]`, a two-way message link between servers `u` and `v`. A message takes one second to cross one link. Every server can reach every other one through the links.

Server `0` is the master. Every other server sends one message to the master at the start of second 0. Each message takes the quickest route, and as soon as the master gets a message, it sends a reply straight back along the same route.

A data server keeps waiting for its reply. From second 1 on, at the start of every second, a data server that has no reply yet checks whether `patience[i]` seconds have passed since its last send. If they have, it sends the message again. A reply that has arrived by the start of a second counts, so the server does not send again then. Once a reply has arrived, the server stops sending.

The network is idle at second `t` when no message is on a link and no message reaches a server at second `t`. Return the first second from which the network stays idle.

## Constraints

- `2 <= n <= 10^5`, where `n` is the length of `patience`
- `patience[0] == 0`
- `1 <= patience[i] <= 10^5` for each `i` from 1 to `n - 1`
- `1 <= edges.length <= 10^5`
- Each entry of `edges` holds two servers, `0 <= u, v < n`, with `u != v`
- No link appears twice
- Every server can reach every other one through the links
