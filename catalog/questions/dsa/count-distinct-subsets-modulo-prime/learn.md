## Pattern

Counting choices where each group of equal items contributes independently. Multiply the number of ways for each group.

## Key insight

Positions with the same value compete: a valid choice takes at most one of them. So a value that appears `c` times gives `c` plus one options, and the options for different values combine by multiplying.

## Questions that lead there

1. For the list 2, 2, 3, how many valid choices are there? List them.
2. Can a valid choice contain both 2s? Why not?
3. For a value that appears three times, how many options does it give, counting nothing?
4. Do the options for one value depend on the options for another?
5. What does the answer look like if every value is different?
6. The answer can be huge. Where should you reduce it?

## Traps

- **Treating repeats as one.** Ask: "If ten 1s are in the list, how many different positions can you pick a 1 from?" Let them run `ten-ones`.
- **Forgetting the empty choice.** Ask what a single value with one position gives you, counting the choice of nothing. Let them run `single-element`.
- **Overflow.** Ask what happens to the product before the modulus is applied. Let them run `sixty-four-distinct`.

## Prerequisites

- Hash maps for counting.
- Modular arithmetic: reducing after each multiplication.
- Multiplication principle for counting independent choices.
