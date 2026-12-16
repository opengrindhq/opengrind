## Pattern

Every subset is a skip-or-take choice for each number. So the answers can be built up one number at a time.

## Key insight

Keep every subset you have, and add a copy of each with the next number in it. The old ones skipped the number and the copies took it. So the count doubles every time.

## Questions that lead there

1. Show `question`. What has to come back for a list of two numbers, and which one is easy to forget?
2. For one number in the list, what choices does a subset have?
3. Show `choices` a level at a time, up to the tinted path. How many paths end at the subset that holds only the first number? How many ends will there be after one more number?
4. If you already have every subset of the first few numbers, what does one more number add?
5. Show `doubling` and step through it. Before each step, how many boxes will the next column have? Which ones are kept, and which are copies?
6. In the last column, why can't two boxes hold the same subset, and why is none missing?
7. Why must the new subsets be copies rather than changes to the old ones?
8. Does the value of a number change whether it can be skipped or taken? Once they have answered, show `skipped-zero` and step through it.

## Traps

- **Skipping a zero.** Ask what happens to a subset that holds zero when zero is treated as missing. Let them run `zero-trap`.
- **Dropping the empty subset.** Ask which subset is in the answer even when every number is skipped. Let them run `single-seven`.
- **Changing kept subsets.** Ask whether an earlier subset should change when a new number arrives. Let them run `pair-of-signs`.

## Prerequisites

- Lists and copying a list.
- Counting with powers of two.
- Some comfort with recursion helps, but is not needed for this approach.
