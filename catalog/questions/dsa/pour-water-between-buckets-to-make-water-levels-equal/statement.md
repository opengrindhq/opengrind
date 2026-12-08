Picture a row of containers, one for each index of `buckets`. Container number `i` starts with `buckets[i]` units of liquid.

A transfer moves liquid from one container into another, and it leaks on the way. If you take `x` units out of a container, only `x` multiplied by (100 - `loss`) divided by 100 arrive in the destination. Transfers can be repeated in any order and any number of times.

Find the largest number `T` such that, after some sequence of transfers, every container holds exactly `T` units. Answers within 1e-5 of the exact value count as correct.

## Constraints

- `1 <= buckets.length <= 10^5`
- `0 <= buckets[i] <= 10^4`
- `0 <= loss <= 99`
