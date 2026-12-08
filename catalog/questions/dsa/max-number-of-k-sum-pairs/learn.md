## Pattern

Pair up values that need each other, by counting how many copies each value has.

## Key insight

Each value needs exactly one partner, `k` minus it. Copies of a value can only pair with copies of its partner, so the number of pairs between the two groups depends only on how many copies each side has. The order of the list never matters.

## Questions that lead there

1. For one value, how many other values can it pair with? Does its position in the list matter?
2. If you removed pairs one at a time, would the order of removal change how many pairs you get? Try a small example.
3. Suppose there are three copies of 4 and two copies of 6, and k is 10. How many pairs can you make between them?
4. What about a value that is its own partner? How many copies does one pair use?
5. Can you find the answer from the counts alone, looking at each value once?
6. What goes wrong if you only remember whether a value has been seen, rather than how many times?

## Traps

- **Keeping only which values are waiting.** Ask: "If three 1s arrive before any 5, how many pairs can you make?" Let them run `repeats-trap`.
- **Counting copies of k over 2 as full pairs.** Ask how many copies one operation uses when both values are the same. Let them run `equal-halves-trap`.
- **Counting a pair from both sides.** Ask which side of the pair has already been counted. Let them run `increasing`.

## Prerequisites

- Counting how often each value appears.
- Integer division, and rounding down.
