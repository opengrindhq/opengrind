## Pattern

One lookup per position, where each lookup reads the original array.

## Key insight

Each answer is a direct lookup into the input, so there is no need to search. The only danger is writing answers over the input while later lookups still need the old values.

## Questions that lead there

1. For position 0, what does its value name, and what is stored at that position?
2. Do the answers depend on each other, or only on the original array?
3. If you write the first answer into nums[0], what does a later lookup of nums[0] see?
4. What does a lookup cost, and how many lookups do you need?
5. Where should the answers go if the input must stay as it was?

## Traps

- **Writing answers into the input.** Ask: "After you change nums[0], what does nums[2] point to when you need it?" Let them run `three-cycle-trap`.
- **Copying nums[i] instead of the value it names.** Ask: "Is the answer at position i the value at i, or the value at the position i names?" Let them run `single-cycle-six`.

## Prerequisites

- Arrays and indexing, including an index taken from a value in the array.
- The difference between reading a value and using it as a position.
