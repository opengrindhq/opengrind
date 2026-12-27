## Pattern

Interval dynamic programming: count inside every stretch of the string, with shorter stretches ready first.

## Key insight

Sort palindromes by their end letter. For each letter, only its first and last place in the stretch matter. That pair makes every palindrome any other pair of the letter makes.

## Questions that lead there

1. Show `question`. Name a palindrome you can make here in more than one way. How many times should it count?
2. How would you count them with no cleverness at all? Show `every-choice`, then step through it.
3. Which steps found a palindrome the set already had? How many choices are there for 1,000 letters?
4. Look at the palindromes that start and end with `a`. What can be inside them?
5. The string aaba has three pairs of a's. What does each pair make? Show `widest-pair`, one row at a time.
6. Does any pair make a palindrome that the first and last `a` don't? Why not?
7. So for one letter in a stretch, what do we add when it appears once? What do we add when it appears more often?
8. Could an `a` palindrome ever equal a `b` palindrome? What does that let us do with the counts?
9. Which cells must be ready before this one? Show `stretches`, then step through it.
10. At the last step, why is the `a` at place 1 not given a pair of its own?

## Traps

- **Wrapping around every pair of a letter.** The same palindrome is counted once per pair. Let them run `three-same`: it returns 5, not 3.
- **Using a pair only when it sits at both ends of the stretch.** The first and last place can be further in. Let them run `example-1`: it returns 2, not 6.
- **Forgetting the pair itself.** The cell between two neighbours is 0, so the two-letter palindrome needs its own 1. Let them run `two-same`: it returns 1, not 2.
- **Filling the rows from the top.** The cell between the pair is still 0 when it is read. Let them run `example-1`: it returns 4, not 6.
- **Forgetting the modulo.** Short strings hide it. Let them run `repeated-block`.

## Prerequisites

- Filling a table where each cell uses earlier cells.
- What a palindrome is, and deleting letters while keeping the order.
- Taking a remainder at each step of a long sum.
