## Pattern

Greedy on the part that decides the rest. The first `k` digits fix the whole string, so try the input's own first, and go up by one only if you must.

## Key insight

Each prefix of `k` digits makes one stable string, and a larger prefix makes a larger string. A prefix below the input's own is too small from the start, and one above it is always large enough. So the answer uses the input's own prefix, or the very next one.

## Questions that lead there

1. Show `question`. If I tell you the first `k` digits of a stable string, how much of the rest can you still choose?
2. How would you find the answer with no cleverness at all? Show `every-prefix`, then step through it.
3. Which digit made 444 too small? Which digit made 555 too small?
4. How many prefixes would there be to try when `k` is 20?
5. Take any prefix smaller than the input's own. Do you need to look past it to compare? What about a larger one?
6. So which single prefix needs a full comparison? Show `compare`, then step through it.
7. What if the comparison reaches the end with no difference?
8. Suppose that copy is too small. Which prefix comes next? Show `next-prefix`, then step through it.
9. Why does nobody compare the second copy with the input?
10. The prefix is 499 and has to go up by one. Show `carry`, then step through it.
11. What would happen if every digit of the prefix were 9?

## Traps

- **Raising a prefix that already works.** Ask: "Is the first copy large enough?" Let them run `example-1`.
- **Asking for a strictly larger copy.** Ask: "What if the input is already stable?" Let them run `equal-stable`.
- **Raising only the last digit.** Ask: "What comes after 499?" Let them run `bump-with-carry`.
- **Turning the prefix into an ordinary integer.** Ask: "How many digits can the prefix have, and which integer type holds that many?"

## Prerequisites

- Comparing two strings of the same length from the left.
- The remainder `i mod k`, to find which digit is copied to position `i`.
- Adding one on paper, with a carry.
