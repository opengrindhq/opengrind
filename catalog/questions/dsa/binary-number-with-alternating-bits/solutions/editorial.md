## Compare the bits as a whole

Two neighbouring bits are different exactly when they XOR to one. So if we line the number up against itself shifted right by one place, each position of the result tells us whether that bit and the bit above it differ.

Let `x` be `n` XOR `n >> 1`. For the answer to be true, every neighbouring pair must differ, so every bit of `x` must be one. A number that is all ones has the form `2^k - 1`, and for those, `x AND (x + 1)` is zero. So the check is `(x & (x + 1)) == 0`.

The top bit of `n` always gives a one in `x`, because the bit above it is zero. That is why the check needs all ones and not just a nonzero value.

The time is O(log n), because the number has about 31 bits, and the space is O(1). A simpler method writes the binary digits as text and compares neighbours. It is correct, but it builds a string the number does not need.

Walkthrough on `42`, which is `101010`:

1. `42 >> 1` is `10101`, which is 21.
2. `42 XOR 21` is `111111`, which is 63.
3. `63 AND 64` is 0, so the answer is true.

Every neighbouring pair in `101010` differs, and every bit of 63 is one.
