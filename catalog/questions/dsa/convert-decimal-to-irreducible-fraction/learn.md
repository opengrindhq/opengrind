## Pattern

Turn the input into one exact fraction, then divide its top and bottom by their largest shared factor, found with Euclid's algorithm.

## Key insight

The integer part and the eight fractional digits make one top number over ten to the eighth. A number that divides both the top and the bottom also divides what is left over when one is measured by the other. So the larger one can be swapped for the leftover until nothing is left over. The last number is the largest shared factor.

## Questions that lead there

1. Show `question`. What does the last of the eight fractional digits count?
2. How many of those make up the integer part? Show `join`, then step through it. Why is the bottom the same for every input?
3. Which number could you divide both the top and the bottom by, without changing the value?
4. Both often end in zeros. Is dividing by ten enough? Show `only-tens`, then step through it. What do 5 and 10 still share?
5. How would you find the largest shared factor with no cleverness, and how many tries could that take?
6. Think of the top and the bottom as two lengths. Lay the shorter along the longer. Must a length that fits both also fit the leftover?
7. Which two lengths do you go on with, and when do you stop? Show `measure`, then step through it.
8. Divide both by what you found. Could the two results still share a factor? Show `divide`, then step through it.

## Traps

- **Dividing only by ten.** Ask what 5 over 10 still share. Let them run `half-trap`.
- **Dropping the integer part.** Ask what the integer part adds to the top. Let them run `three-quarters-trap`.
- **Forgetting the scale.** Ask what happens if the integer part is added to the eight digits as it is. Let them run `scale-trap`.
- **Using 32-bit integers.** Ask how large the top can get. Let them run `max-whole-overflow`.

## Prerequisites

- Integer division and remainders.
- Dividing the top and bottom of a fraction by the same number keeps its value.
