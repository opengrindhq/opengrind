## Pattern

Remember what you have passed, so that each new item needs one quick question about the past instead of a search through it.

## Key insight

A matching pair is always complete when its second value arrives. So one pass that remembers the earlier values finds every pair, as long as it checks both the double and the half of each new value.

## Questions that lead there

1. How many pairs are there in an array of 500 values?
2. When two values form a pair, which one is seen first?
3. If you have seen the half already, what do you need to ask about the current value?
4. If the double was seen already, what is the question then?
5. What goes wrong with integer division for an odd value?
6. Can one position count as a pair with itself?

## Traps

- **Checking only the double.** Ask what happens when the half comes first. Let them run `half-first`.
- **Putting every value in the set first.** Ask whether a single zero is twice itself. Let them run `zero-trap`.
- **Halving odd values.** Ask what integer division does to 3. Let them run `min-size-odd-half`, and for negative odd values `negative-odd-floor` and `negative-odd-trunc`.

## Prerequisites

- Arrays and a single pass over them.
- Sets, and checking whether a value is in one.
