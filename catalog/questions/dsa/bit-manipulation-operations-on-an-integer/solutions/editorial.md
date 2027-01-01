## Edit the binary digits

The question is about one binary digit of `n`, but the code holds `n` as a whole number. We need a way to reach a single digit.

The most direct way is to write the digits out. Take `n % 2` for the lowest digit, halve, and repeat. This puts the digits in a list with bit 0 first. Keep going until the list reaches position `i`, because `i` can lie above the highest 1 of `n`.

Now every answer is easy. `digits[i]` answers the first item. To set, clear or flip, put the new digit at position `i` while reading the list back as a number. The sum of the digits is the count.

This is correct, but it takes `n` apart and rebuilds it three times to change one digit. The list has as many digits as `n` has, or `i + 1` if that is more. So it takes O(log n + i) time and the same space.

## Shift a single-bit mask

One operator can change one digit and leave the rest alone. It needs a second number that marks the place.

That number is `mask = 1 << i`, a 1 moved up `i` places. Its only 1 is at position `i`. A number used to pick out bits like this is called a mask. Its opposite, `~mask`, has a 0 at position `i` and a 1 everywhere else.

Each operator works on every column separately:

- **Check:** `n & mask`. AND needs two 1s, so every column but bit `i` becomes 0.
- **Set:** `n | mask`. OR with 1 gives 1, and OR with 0 changes nothing.
- **Clear:** `n & ~mask`. AND with 0 gives 0, and AND with 1 changes nothing.
- **Flip:** `n ^ mask`. XOR with 1 swaps the digit, and XOR with 0 changes nothing.

The picture below runs all four on the first example, where bit 1 is 0. Watch the tinted column. In the last three rows, every other column still matches `n`.

<figure data-figure="bit-is-zero"></figure>

In the second example the bit is 1. Now setting changes nothing, and clearing and flipping agree.

<figure data-figure="bit-is-one"></figure>

### Traps

When bit `i` is set, `n & mask` is what the bit is worth, such as 4, not 1. So return 1 whenever it is not zero. Shifting right, `n >> i`, has a similar problem, since the higher bits are still there. On `high-bits-trap`, `n = 6` and `i = 1`, it gives 3. `(n >> i) & 1` keeps just the one bit.

XOR can't stand in for clearing. On `low-zero-bit`, `n = 6` and `i = 0`, the bit is already 0, so XOR turns it on and gives 7. The answer is 6.

### Count the set bits

The mask looks at one position. Counting needs them all, but the loop can skip the zeros.

Taking 1 away from a number turns its lowest 1 into 0 and the 0s to its right into 1s. Everything further left stays. So `current & (current - 1)` is `current` without its lowest 1. Repeat until nothing is left, and the number of steps is the count.

<figure data-figure="count-ones"></figure>

### Cost

The first four answers take a fixed number of operations, so they are O(1) here, where `n` fits in one machine integer. The count takes O(k) time, where `k` is the number of set bits, at most 29 for these inputs. Only a few integers are stored, so the space is O(1).
