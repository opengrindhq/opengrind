## Pattern

Counting pairs in one pass with a frequency array: each number is matched against tallies of the numbers before it.

## Key insight

An earlier number matters only through its first digit, and there are nine of those. So nine tallies can stand in for every earlier number.

## Questions that lead there

1. Show `question`. Which digit of 13 matters when it is paired with 24, and which digit of 24?
2. When do two digits share no factor other than 1? Try 2 and 7, then 2 and 6, then 1 and 8.
3. How would you count the pairs with no cleverness at all? Show `every-pair`, then step through it.
4. Look at the finished rows for 23 and 27. Where both have a cell, why do they agree?
5. So what does a later number need to know about the numbers before it?
6. How many different first digits can there be?
7. What could you keep as you walk along the list? Show `tally-digits`, then step through it.
8. At 19, one yes adds 2 pairs. Which two numbers are they with?
9. Should a number join its tally before or after its own pairs are counted?

## Traps

- **Comparing whole numbers.** Ask which parts of 12 and 24 the rule looks at. Let them run `trap-whole-numbers`.
- **Swapping the two digits.** The first digit belongs to the earlier number. Let them run `trap-whole-numbers`, where the swapped digits are 2 and 2.
- **Joining the tally first.** The number then meets its own first digit. Let them run `same-ones`, which returns 6 instead of 3.
- **Adding 1 for each digit that works.** Add the whole tally, since several earlier numbers can share a first digit. Let them run `same-ones`, which returns 2 instead of 3.
- **Counting pairs of different digits.** Different digits can still share a factor, like 6 and 9. Let them run `digits-one-to-nine`.

## Prerequisites

- Getting the last digit with `% 10`, and the first digit by dividing by 10 or from the text of the number.
- The greatest common divisor of two small numbers.
- An array used to count how often something appears.
