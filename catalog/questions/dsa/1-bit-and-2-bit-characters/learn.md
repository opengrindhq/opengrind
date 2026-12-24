## Pattern

A walk from the left where each item's first value says how long the item is, and so where the next one starts.

## Key insight

The first bit of a character gives its length, so each start gives the next start. The last bit stands alone exactly when the walk lands on it.

## Questions that lead there

1. Show `question`. The last bit is 0. Which two characters could it belong to?
2. Say the bit before it is 1. Does that settle the answer? What are the two cases?
3. Which position in the list certainly starts a character?
4. That character starts with 1. How long is it? Do you need to read its second bit to know?
5. So where does the next character start? What if the first bit had been 0? Show `lengths`, then step through it.
6. The pointer ends past the list. Which character does the last bit belong to?
7. Show `misses`, then step through it. Before each step, ask where the pointer goes next.
8. The 0 at position 3 didn't start a character. Why not?
9. Show `lands`, then step through it. This list also ends in 1, 0. Why is its answer different?
10. How can one sum give the length of a character from its first bit?

## Traps

- **Looking only at the bit before the end.** Ask: "Does that 1 start a character, or was it already taken?" Let them run `ones-pair-trap`.
- **Counting every 1.** Ask: "Can a 1 near the front change how the end is split, once a 0 has ended its character?" Let them run `total-ones-trap`.
- **A list of one bit.** Ask what the code reads when nothing comes before the last bit. Let them run `lone-zero`.
- **Walking one position too far.** If the loop also handles the last bit, the walk always ends past the list. Ask what is left to compare. Let them run `ones-pair-trap`.

## Prerequisites

- Reading a list by position.
- A loop that can move forward by more than one position.
