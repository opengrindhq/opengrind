You are given an integer array `nums` and a target `k`.

An integer `h` is *allowed* for the current array if all the entries strictly greater than `h` are equal to each other. For example, in `[10, 8, 10, 8]` the value `h = 9` is allowed, because the only entries above 9 are the two 10s. But `h = 5` is not allowed, because both 8 and 10 are above 5.

One operation picks an allowed `h` and, for every entry greater than `h`, sets it to `h`. Entries that are not greater than `h` stay as they are. The array changes after each operation, so the next `h` must be allowed for the new array.

Return the fewest operations that make every entry equal to `k`. If that is impossible, return `-1`. If every entry already equals `k`, the answer is `0`.

The picture shows the first example, with `k = 3`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
- `1 <= k <= 100`
