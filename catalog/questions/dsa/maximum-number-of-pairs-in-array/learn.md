## Pattern

Tally the items by value, then work out each group's share from its size.

## Key insight

Pairs only form between equal values, so each value can be counted separately. A value with c copies gives c // 2 pairs and c % 2 leftover copy, and the order in the list does not matter.

## Questions that lead there

1. Which values can pair with which?
2. Do the positions of the values in the list change the answer?
3. For one value with seven copies, how many pairs can it make?
4. How many copies of that value are left at the end?
5. So what do you need to know about each value before you add them up?

## Traps

- **Pairing neighbours.** Ask: "Do equal values have to be next to each other to be removed?" Let them run `adjacent-trap`.
- **Counting each value once.** Ask how many pairs a value with six copies can make. Let them run `six-twos`.
- **Dropping the odd copy.** Ask where the extra copy of a value with an odd count goes. Let them run `odd-triple`.

## Prerequisites

- Counting items in a list, with a dictionary or an array of counters.
- Integer division and remainder.
