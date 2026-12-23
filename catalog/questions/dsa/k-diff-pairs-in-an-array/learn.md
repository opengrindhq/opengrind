## Pattern

Count the values in a hash map, then give each different value one look-up for its partner.

## Key insight

A pair with gap `k` is fixed by its smaller value: the other one must be exactly `k` above it. So each different value asks once, and each pair is counted once. When `k` is zero the partner is the value itself, so the count must be at least two.

## Questions that lead there

1. Show `question`. Which numbers here are 3 apart? Does the second 9 make a new pair?
2. How would you count the pairs with no cleverness at all? Show `every-pair`, then step through it.
3. What keeps (6, 9) from being counted twice at the last step?
4. How many pairs of positions does a list of 10,000 numbers have?
5. Say 6 is the smaller value of a pair with gap 3. What must the other value be?
6. How can you find out whether that number is in the list without reading the list again?
7. Show `look-up`, then step through it. Why does 4 never look down to 1?
8. When the gap is zero, what is a value's partner? What does the look-up say now?
9. What do we need to know about a value before it can pair with itself? Show `zero-gap`, then step through it.

## Traps

- **Counting positions instead of values.** Ask: "If the value 2 appears twice, how many pairs does it make with 7?" Let them run `repeats-trap`.
- **Treating a gap of zero like any other gap.** Ask: "With a gap of zero, what is the partner of 8?" Let them run `zero-k-trap`.
- **Pairing a position with itself.** Ask: "Can one position be both halves of a pair?" Let them run `one-element`.
- **Looking both up and down.** Ask: "At which of its two values is (1, 4) counted?" Let them run `example-1`.

## Prerequisites

- Counting with a hash map, and looking up a key.
- Nested loops, and why checking every pair costs n squared.
