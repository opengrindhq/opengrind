## Pattern

Count how often each value appears, then use those counts to decide what to add.

## Key insight

Whether a value counts depends on how many times it appears in the whole list, not on where it sits. One walk through the list can collect every count, so no value needs its own scan.

## Questions that lead there

1. For one value, how would you find out how often it appears?
2. If you do that scan for every value, how many times do you go through the list?
3. What must you know about a value that appears three times?
4. Could one walk through the list record a number for each value?
5. Once every value has its number, which values should go into the total?

## Traps

- **Summing distinct values.** Ask whether a value that appears twice should still be added. Let them run `pair-trap`.
- **Taking a value back out on every repeat.** Ask what the running total does on a third copy. Let them run `triple-trap`.

## Prerequisites

- Looping over a list and reading one value at a time.
- Keeping a running total in a variable.
