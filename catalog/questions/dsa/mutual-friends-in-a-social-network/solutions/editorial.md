## Nested scan

Start with the simplest idea. For each friend of `a`, scan the whole friend list of `b` to see whether that person is there too. With `d_a` friends for `a` and `d_b` for `b`, the work is O(d_a * d_b) time, and the answer needs O(k) space. It's correct, and most people write it first. It gets slow when both people have long lists.

## Hash set lookup

Put the friends of `b` in a hash set first. A set checks whether a person is in it in constant time on average, so each friend of `a` costs one lookup. Keep the ones found, then sort them, because the answer must be in ascending order.

On the first example, take `a` = 0 and `b` = 1. The friends of 0 are 1, 2 and 3. The friends of 1 are 0, 2 and 4, so the set holds 0, 2 and 4. Check each friend of 0: 1 is not in the set, 2 is, and 3 is not. The answer is [2].

The time is O(d_a + d_b + k log k): one pass to build the set, one lookup per friend of `a`, and a sort of the k answers. The space is O(d_b + k) for the set and the answer.
