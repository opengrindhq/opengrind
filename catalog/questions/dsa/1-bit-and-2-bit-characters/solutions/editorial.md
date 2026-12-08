## Parse from the left

A character is either a lone `0`, or a `1` that takes the bit after it. So the first bit at any point tells you how far to move: past a `0` you move one bit, past a `1` you move two. Start at the first bit and keep moving until you reach the last bit. If you land exactly on it, the final bit is a character of its own, and the answer is `true`. If the walk passes it, the final bit is the second half of a two-bit character, and the answer is `false`.

On the first example, `bits = [1, 1, 1, 0, 1, 0]`, the last index is 5:

| Position | Bit | Move | Next position |
|---|---|---|---|
| 0 | 1 | two bits (11) | 2 |
| 2 | 1 | two bits (10) | 4 |
| 4 | 1 | two bits (10) | 6 |

The walk ends at position 6, past the last index 5, so the answer is `false`.

The walk visits each character once and each step is constant work, so the time is O(n) and the space is O(1).

Looking only at the bit before the end is not enough, because a 1 there may be the first half of a character. Counting all the 1s is not enough either: what matters is how the bits group into characters, not how many 1s there are.
