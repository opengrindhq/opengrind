## Pattern

Count what can't be paired, then compare that count with a range of allowed answers.

## Key insight

A palindrome has at most one letter without a partner, the one in its middle. So the letters with an odd count set a floor on how many palindromes are needed. Splitting a pair apart raises the count one at a time, up to the length of the string.

## Questions that lead there

1. Can one palindrome hold a letter that appears only once? Can it hold two?
2. So what is the fewest palindromes a string could need?
3. Could you ever get more palindromes than there are letters?
4. How would you count the letters that have an odd count without storing every count?
5. Given that count, what two numbers must k sit between?

## Traps

- **Forgetting the upper bound.** Ask whether k can exceed the length of the string. Let them run `too-many-parts`.
- **Demanding an exact match.** Ask whether a pair of equal letters can be split into two palindromes. Let them run `one-short-of-odd`.

## Prerequisites

- Palindromes and what makes one.
- Counting with a set or a small array, in one pass.
