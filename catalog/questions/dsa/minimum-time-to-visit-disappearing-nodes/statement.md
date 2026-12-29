There are `n` junctions, numbered from `0` to `n - 1`. Each entry `edges[i] = [u, v, length]` is a two-way road between junctions `u` and `v`. Crossing it in either direction takes `length` units of time.

Junction `i` vanishes at time `disappear[i]`. You can stop at it or pass through it only if you arrive strictly before that time.

You start at junction 0 at time 0. Return an array `answer`, where `answer[i]` is the least time at which you can arrive at junction `i`. If you can't arrive before it vanishes, `answer[i]` is `-1`.

Two junctions may be joined by several roads. Some junctions may have no route from junction 0 at all.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 5 * 10^4`
- `0 <= edges.length <= 10^5`
- `edges[i] == [u, v, length]`
- `0 <= u, v <= n - 1`
- `1 <= length <= 10^5`
- `disappear.length == n`
- `1 <= disappear[i] <= 10^5`
