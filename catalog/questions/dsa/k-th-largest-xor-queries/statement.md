You get `q` queries as three lists of length `q`: `kinds`, `xs` and `ks`. Query `i` is `kinds[i]`, `xs[i]` and `ks[i]`, counting from 0. A collection of stored values starts empty, and every query adds exactly one value to it.

- If `kinds[i]` is 1, store `xs[i]` in the collection.
- If `kinds[i]` is 2, find the `ks[i]`-th largest value in the collection, counting repeats (in 5, 5, 3 the 2nd largest is 5). Call it `v`. Compute `xs[i]` XOR `v`, take the result modulo 1000000007, output it, and store that same result in the collection.

XOR compares two numbers bit by bit: a bit of the result is 1 where the two differ, so 6 XOR 5 is 3.

<figure data-figure="question"></figure>

Return every output from the kind 2 queries, in query order. If there are none, return an empty list.

## Constraints

- `1 <= q <= 10^5`
- Each `kinds[i]` is 1 or 2, and `kinds[0]` is 1.
- `0 <= xs[i] <= 10^9`
- If `kinds[i]` is 1, then `ks[i]` is 0.
- If `kinds[i]` is 2, then `1 <= ks[i] <= i`. Before query `i`, the collection holds exactly `i` values, so there is always a k-th largest.
