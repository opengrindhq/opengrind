## Pattern

One pass over several lists, keeping a tally for each value.

## Key insight

Inside one list each value appears once. So a value's tally equals the number of lists exactly when it is in every list.

## Questions that lead there

1. If there were only two lists, how would you find the values in both?
2. What changes when there is a third list?
3. Could you check each value against every list one at a time? How much work is that?
4. What does a value's tally tell you about the lists it appears in?
5. Once every list is read, which tallies should you keep?

## Traps

- **Stopping at two lists.** Ask what the third list does to the answer. Let them run `third-list-blocks`.
- **Keeping values in at least two lists.** Ask whether a value missing from one list belongs in the answer. Let them run `value-in-two-of-three`.

## Prerequisites

- Arrays and a single pass over them.
- Basic counting with a table indexed by value.
