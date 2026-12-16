## Pattern

Every answer is a yes-or-no choice for each number, so build the answers one number at a time.

## Key insight

Each new number doubles the count. Every subset found so far is kept, and a copy with the number added is made from each. Copying first keeps the old subsets intact.

## Questions that lead there

1. How many subsets does a list of three numbers have, and why?
2. Once you know every subset of the first numbers, what does one more number add?
3. Show the `doubling` picture. Which subsets are new after the last number, and where did each one come from?
4. Why must the new subsets be copies rather than changes to the old ones?
5. Which subset is easiest to forget, and where does it come from?
6. Does a number's value change whether it can be kept or dropped?

## Traps

- **Skipping a zero.** Ask what happens to a subset that holds zero when zero is treated as missing. Let them run `zero-trap`.
- **Dropping the empty subset.** Ask which subset is in the answer even when every number is dropped. Let them run `single-seven`.
- **Changing kept subsets.** Ask whether an earlier subset should change when a new number arrives. Let them run `pair-of-signs`.

## Prerequisites

- Lists and copying a list.
- Counting with powers of two.
- Some comfort with recursion helps, but is not needed for this approach.
