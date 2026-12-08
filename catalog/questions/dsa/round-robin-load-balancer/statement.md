You are building a class `RoundRobinLoadBalancer` that deals requests across a set of servers in a fixed rotation.

The class is created from a list of server names. Each call to `next()` returns the server whose turn it is, then passes the turn on. The turn starts at the first server in the list and, once the last server has had its turn, comes back to the first.

`add(server)` appends a server to the end of the rotation. `remove(server)` drops a server from the rotation. If the dropped server was the one whose turn was next, the turn passes to the server that followed it, wrapping to the front if needed. Otherwise the turn stays with the server it was already on.

Every call to `next()` works over the servers in the rotation at that moment.

## Constraints

- `1 <= len(servers) <= 1000` when created.
- Server identifiers are distinct, use lowercase letters or digits, and are 1 to 10 characters long.
- `add` is only called with a server that is not present; `remove` is only called with a server that is present.
- `remove` is never called when only one server is left, so `next()` always has a server to return.
- At most 1000 servers are present at any time.
- At most 100,000 calls in total to `next`, `add` and `remove`.