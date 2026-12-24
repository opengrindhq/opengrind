## Pattern

Running extremes: keep the best few values read so far, and update them as each new number arrives.

## Key insight

Once three larger distinct values have been read, a number can never be the third largest. So three slots are enough. Each number is a repeat of a held value, or takes a slot, or is too small to matter.

## Questions that lead there

1. Show `question`. Which value is the third largest here? Do you count the repeats?
2. What if you sort the list and read the third place? Show `each-once` up to the third place. What went wrong?
3. What has to happen before you count places? Show the rest of `each-once`.
4. Sorting puts every value in order. How many of those places do you read?
5. You have read three different values, and all are larger than 4. Can 4 still be the answer?
6. So how many values do you need to remember at any moment?
7. A new number beats the largest one you hold. What happens to the others? Show `hold-three`, then step through it.
8. In that picture, 4 falls out and then comes back. Why is it safe to have forgotten it?
9. What should you return if the third slot is still empty at the end? Show `short-list`, then step through it.

## Traps

- **Repeats at the top.** Ask how many slots a repeated largest value should take up. Let them run `repeated-top-trap`.
- **A repeat of the second value.** Ask whether a number is compared with every slot or only the first. Let them run `repeat-middle`.
- **A value at the 32-bit limit.** Ask what an empty slot holds, and whether a real input could equal it. Let them run `int-min`.
- **Overwriting instead of moving down.** Ask where the old largest value goes when a larger one arrives. Let them run `ascending`.
- **Too few distinct values.** Ask which value is the answer when there are only two. Let them run `two-distinct`.

## Prerequisites

- A single pass over a list.
- Putting a value into a short ordered list, and moving the smaller ones down.
