## Pattern

Count what can't be paired, then check that the target lies between the fewest and the most.

## Key insight

A palindrome has room for one letter without a partner: its middle. So the letters with an odd count set the fewest palindromes. Taking pairs apart adds one palindrome at a time, up to one for each letter.

## Questions that lead there

1. Show `question`. Can you put all six letters into one palindrome? What gets in the way?
2. Show `partners` up to its first palindrome. Which places need an equal letter somewhere else, and which place doesn't?
3. Show the partners and the middle. Where can the `b` go? Then show the second palindrome.
4. A letter appears three times. How many of its copies are left without a partner? What if it appears four times?
5. So what is the fewest palindromes a string needs?
6. How would you find the letters without a partner in one pass? Show `pair-off`, then step through it.
7. Show `every-k` with only the fewest. How could you make one palindrome more from the same letters?
8. Step through the rest of `every-k`. When does it have to stop?
9. So which two numbers must `k` lie between, and why is no `k` between them skipped?

## Traps

- **Forgetting the upper bound.** Ask whether there are enough letters for that many palindromes. Let them run `too-many-parts`.
- **Asking for exactly the fewest.** Ask what a pair of equal letters can become when it is taken apart. Let them run `one-short-of-odd`.
- **Counting only the letters that appear once.** Ask what happens to the third copy of a letter. Let them run `example-4`.
- **Counting the different letters.** Ask whether a letter that appears twice needs a middle. Let them run `one-short-of-odd`.

## Prerequisites

- What a palindrome is.
- A set, or a small array of flags, filled in one pass.
