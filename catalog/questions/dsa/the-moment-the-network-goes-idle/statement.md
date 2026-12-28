A network has `n` servers, numbered `0` to `n - 1`. Each entry `edges[i] = [u, v]` is a two-way link between servers `u` and `v`. A message takes one second to cross a link, and any number of messages can share a link.

Server `0` is the master. At the start of second 0, every other server sends one message to the master by a shortest route. The moment the message arrives, the master sends a reply back along the same route.

A server that is still waiting sends its message again every `patience[i]` seconds:

- At the start of each second from second 1 on, it checks whether a reply has arrived. A reply that arrives in that very second counts.
- With no reply yet, it sends again if `patience[i]` seconds have passed since its last send.
- After its first reply, it never sends again. Messages already sent still finish their trip, and each gets a reply.

The network is idle at a second when no message or reply is on a link and none is reaching a server. Return the first second from which the network stays idle.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`, where `n` is the length of `patience`
- `patience[0] == 0`, since the master never waits
- `1 <= patience[i] <= 10^5` for each `i` from 1 to `n - 1`
- `1 <= edges.length <= 10^5`
- `0 <= u, v < n` and `u != v` for each link
- No link appears twice
- Every server can reach every other one through the links
