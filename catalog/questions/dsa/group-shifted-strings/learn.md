## Pattern

Give each item a canonical key, so that items which are equivalent share the same key.

## Key insight

A shift moves every letter by the same amount. Measured from the first letter, with wrap-around, the steps between letters never change. Strings with equal steps are shifts of each other.

## Questions that lead there

1. What stays the same when every letter of a string moves forward by one?
2. What is the step from z to a? How would you measure it?
3. If you measure each letter from the first letter, what does a shifted copy look like?
4. Can two strings be shifts of each other if they have different lengths?
5. What single value could you store for each string, so that shifted copies store the same one?

## Traps

- **Forgetting to wrap.** Ask: "What is the step from z to a?" Let them run `wrap-pair`.
- **Checking only the ends.** Ask: "Must the middle letters match too?" Let them run `gap-trap`.

## Prerequisites

- Modular arithmetic on letters, with ord or char codes.
- Grouping items by a key in a dictionary or map.
