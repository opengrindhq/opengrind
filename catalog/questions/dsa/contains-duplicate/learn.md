## Pattern

Remembering what you have already passed, so that each new value can be checked against it at once.

## Key insight

A repeat is a value you have seen before. If the things you have seen are kept somewhere you can ask quickly, a single pass is enough.

## Questions that lead there

1. Write the pair check out in full. How many pairs is that for 100,000 values?
2. In a single walk, what do you know about the values that came before the current one?
3. What do you need to know about the earlier values to decide about the current one?
4. Which kind of store lets you answer that question without looking at every earlier value?
5. Does the order of the values matter for this question?

## Traps

- **Opposite signs.** Ask whether 5 and -5 are the same value. Let them run `opposite-signs`.
- **The last pair.** Ask which pair your loop compares last. Let them run `duplicate-at-end`.
- **Adding before checking.** Ask what happens to a value the first time it is seen. Let them run `single`.

## Prerequisites

- Looping over a list, and the cost of a nested loop.
- Sets: adding a value, and asking whether it is present.
