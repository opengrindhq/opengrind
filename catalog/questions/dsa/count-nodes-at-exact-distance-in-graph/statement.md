Picture `n` stations, labelled 1 through `n`, joined by two-way links listed in `edges`. Each link joins two stations. A station may appear in several links, and a link may join a station to itself.

You will also receive several questions. Each question is a pair `[S, T]`. For it, count the stations whose fewest-link route from station `S` is exactly `T` links long. Station `S` is zero links away from itself. A station with no route to `S` is never counted.

Return the answers in the same order as the questions.

The function receives `n`, `edges` as a list of pairs `[u, v]`, and `queries` as a list of pairs `[S, T]`.

## Constraints

- `1 <= n <= 3000`
- `1 <= len(edges) <= 10000`
- `1 <= u, v <= n` for every edge
- `1 <= len(queries) <= 100`
- `1 <= S <= n` for every query
- `0 <= T <= n` for every query
