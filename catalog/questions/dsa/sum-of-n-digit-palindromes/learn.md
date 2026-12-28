## Pattern

Count how much each digit place adds to the answer, not how much each number adds (the contribution technique).

## Key insight

In each place, every digit appears equally often. So a place adds the sum of the digits, times how often each one appears, times what the place is worth. A palindrome's digit stands in two places, so the two are handled together.

## Questions that lead there

1. Show `question`. Why does 23 not count, and why not 00?
2. You know the first half of a palindrome. What can you say about the second half?
3. So how would you go through all of them? Show `every-palindrome`, then step through it.
4. Look at the finished picture. What do the tens digits add to? And the ones digits?
5. How could you get the total from those two sums alone?
6. Now take four digits. How many palindromes have 3 as their outer digit? Show `digit-by-digit` at its start and let them count.
7. How many have 3 as their inner digit? Why is that not the same number?
8. In which places does the outer digit stand, and what is it worth in total? Step through `digit-by-digit`.
9. What changes when the number of digits is odd?

## Traps

- **Letting the first digit be 0.** Ask how many three-digit palindromes have 3 in the middle, and list them. Let them run `three-digit-trap`, then put up the picture leading-zero.
- **Counting the middle digit twice.** Ask how many places the middle digit stands in. Let them run `three-digit-trap`.
- **Forgetting the second place.** A digit of the first half stands on the right too. Let them run `two-digit`.
- **32-bit sums.** Ask how large the answer gets, and which type holds it in Java or C++. Let them run `seven-digit`.

## Prerequisites

- Place value: a number is each digit times its power of ten.
- Counting choices by multiplying them.
