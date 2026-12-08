## Pattern

Running extremes: keep the best few values seen so far and update them as each new value arrives.

## Key insight

Only three values can ever be the answer, so there is no need to sort everything. A new value either repeats one you hold, or it moves into one of three slots. Each number does a small, fixed amount of work.

## Questions that lead there

1. What does the question count: values or entries?
2. If a value appears three times at the top, does it count three times?
3. How many values do you really need to remember at any moment?
4. What should happen to the held values when a new one beats the largest?
5. What does the answer look like when there are only two distinct values?

## Traps

- **Repeats at the top.** Ask how many slots a repeated largest value should take up. Let them run `repeated-top-trap`.
- **A value at the 32-bit limit.** Ask what an empty slot holds, and whether a real input could equal it. Let them run `int-min`.
- **A repeat of the second or third value.** Ask whether a repeat is only checked against the top. Let them run `repeat-middle`.
- **Too few distinct values.** Ask which value is the answer when there are only two. Let them run `two-distinct`.

## Prerequisites

- A single pass over a list.
- Keeping a few values in order, and shifting them down when one is inserted.
