A long sequence of numbers is stored in a short form. The array `encoding` is read in pairs `(count, value)`: the number `value` appears `count` times in a row. The pairs follow one after another. A pair with a count of zero adds nothing.

<figure data-figure="question"></figure>

Implement the class `RLEIterator`, which walks through that sequence:

- `RLEIterator(encoding)` starts at the beginning of the sequence that `encoding` describes.
- `next(n)` uses up the next `n` elements and returns the value of the last one. If fewer than `n` elements remain, it uses up all of them and returns `-1`.

Each call continues from where the previous call stopped.

## Constraints

- `2 <= encoding.length <= 1000`
- `encoding.length` is even
- `0 <= encoding[i] <= 10^9`
- `1 <= n <= 10^9`
- At most 1000 calls are made to `next`.
