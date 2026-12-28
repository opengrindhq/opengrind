You are given a list of integers `servers`. Each integer is the value of one server, and two servers may have the same value.

You can link any two servers. A link costs the absolute difference of their two values, and it works in both directions.

Choose links so that every server can reach every other one, directly or through other servers. Return the least total cost. A single server needs no links, so its cost is 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= servers.length <= 10^5`
- `0 <= servers[i] <= 10^9`
