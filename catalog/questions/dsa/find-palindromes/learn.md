## Pattern

Build the answers directly from the part that can be chosen, instead of testing every number.

## Key insight

Once the number of digits is fixed, a palindrome is decided by its first half. A bigger first half makes a bigger palindrome. So counting up through the first halves, one digit length at a time, gives every palindrome once and already in order.

## Questions that lead there

1. Show `question`. Why does 121 belong in the answer, and why doesn't 120?
2. What is the simplest way to find them all? Show `every-number`, then step through it.
3. From 10 on, how many green numbers does each row hold? What in the row tells you which one?
4. If `n` is a billion, how many tests is that? About how many of them find a palindrome?
5. Show `first-half` at its first stage. Which digits are left to choose? Step through it.
6. What happens to the palindrome when its first half goes up by one? Why?
7. Show `by-length` at its start. Why take the shorter lengths first? Step through it.
8. At 131 we stop. How do we know that no later number of that length can fit?
9. With `n = 100`, what does the last length give? Show `text-compare`: what goes wrong when we compare text?

## Traps

- **Comparing text.** Ask: "Does the text 99 come before or after the text 100?" Let them run `n-100`.
- **Only even lengths.** Ask: "Can a palindrome have three digits?" Let them run `n-101`.
- **Copying the middle digit.** Ask: "With three digits, which digit has no partner?" Let them run `example-1`.
- **Leaving out the single digits.** Ask: "What are the shortest palindromes?" Let them run `n-9`.
- **Missing the last number.** Ask: "Can the number you were given be part of the answer?" Let them run `n-7`.

## Prerequisites

- A number and its digits as text.
- Reversing a string.
