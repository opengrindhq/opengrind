## Pattern

Build the answers directly from a small part of their digits, instead of testing every candidate.

## Key insight

A palindrome of a given length is fixed by its first half. Mirror that half to get the full number. Walking the halves in increasing order also walks the palindromes in increasing order, so the list comes out sorted without a sort step.

## Questions that lead there

1. How many integers are there from 1 to a billion? Could you check each one in the time you have?
2. Roughly how many palindromes are there below a billion? Compare that with the number of integers.
3. Count the palindromes with three digits. How many are there, and what decides each one?
4. If you fix the first two digits of a four-digit palindrome, what fills the last two?
5. Why does a bigger first half always give a bigger palindrome of the same length?
6. Once a palindrome passes N, what can you say about the rest of its length?

## Traps

- **Only even lengths.** Ask what happens to a three-digit palindrome. Let them run `n-101`.
- **Comparing text.** Ask how the text "99" compares with the text "100". Let them run `n-100`.
- **Leaving out the single digits.** Ask what the shortest palindromes are. Let them run `n-9`.
- **Losing N itself.** If the loop stops one short of N, a palindromic N is missed. Ask whether N can be a palindrome. Let them run `n-7`.

## Prerequisites

- Integers and their digits.
- Reversing a string or a digit list.
