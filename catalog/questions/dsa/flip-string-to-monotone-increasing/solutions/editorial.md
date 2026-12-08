## Try every edge position

The finished string is a block of 0s followed by a block of 1s, so it has one edge between the two. Try every possible edge. For each one, every 1 to its left must flip to 0, and every 0 to its right must flip to 1. Add those counts and keep the smallest total.

This is correct, but each edge costs a full count of both sides. With a string of length `n` there are `n + 1` edges, so the work is O(n²) time, O(1) space beyond the answer.

## One pass with a running cost

Read the string once and keep two numbers: the 1s seen so far, and the fewest flips that leave the part read so far in order.

A 1 can stay as it is, so it only adds to the count of 1s. A 0 has two ways to fit in order. Flip it to a 1, which costs one flip on top of the previous best. Or flip every 1 before it to a 0, which costs the count of 1s. Take the cheaper of the two.

Take `1011`. The 1s seen so far and the best cost start at 0.

| Character | 1s seen | Best cost |
|---|---|---|
| 1 | 1 | 0 |
| 0 | 1 | min(0 + 1, 1) = 1 |
| 1 | 2 | 1 |
| 1 | 3 | 1 |

The answer is 1, from flipping the first character. This takes one pass with constant work per character: O(n) time, O(1) space.
