A long sequence of numbers is stored in a short form. The array `encoding` has even length and is read in pairs. In each pair `(count, value)`, the number `value` appears `count` times in a row, and the pairs follow one after another. Expanding every pair in order gives the whole sequence. A count of zero adds nothing.

Implement the class `RLEIterator`, which walks through that sequence:

- `RLEIterator(encoding)` starts an iterator over the sequence that `encoding` describes.
- `next(n)` uses up the next `n` elements of the sequence and returns the value of the last element used up. If fewer than `n` elements remain, it uses up all of them and returns `-1`.

Each call continues from where the previous call stopped. Once the sequence is used up, every call returns `-1`.

## Constraints

- `2 <= encoding.length <= 1000`
- `encoding.length` is even
- `0 <= encoding[i] <= 10^9`
- `1 <= n <= 10^9`
- At most 1000 calls are made to `next`.
