## Pattern

Search only the few numbers that could be the answer, using the shape of palindromes to build them.

## Key insight

Every palindrome with an even number of digits is a multiple of 11, so 11 is the only one that can be prime. And a palindrome is fixed by its first half, so there are far fewer palindromes than numbers to test.

## Questions that lead there

1. How many numbers would you test between 10^8 and the answer, and how long does each prime test take?
2. Pick a two-digit palindrome, a four-digit one and a six-digit one. Can you divide each by 11?
3. For a five-digit palindrome, which digits are free and which are forced?
4. If you fix the first three digits, what is the whole palindrome?
5. As the first half goes up by one, does the palindrome go up too?
6. Once you have a palindrome that is at least n, what is left to check?

## Traps

- **Forgetting 11.** Ask: "Is there any prime palindrome with an even number of digits?" Let them run `ten-to-eleven`.
- **Forgetting that 2 is prime.** Ask: "Is 2 an even number? Does a rule about evens apply to every even number?" Let them run `two-is-prime`.

## Prerequisites

- Reading a number's digits as a string, and reversing them.
- Trial division up to the square root.
