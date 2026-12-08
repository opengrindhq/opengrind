## Pattern

Keep a range of possible answers, and make each guess split it in two.

## Key insight

Each reply says which side of the guess the secret is on. So one guess can rule out half of the numbers still possible, and the range shrinks very fast.

## Questions that lead there

1. If you guess 1, then 2, then 3, how many guesses might you need when n is two billion?
2. Which guess tells you the most about where the secret is?
3. After a reply, which numbers are still possible?
4. How many guesses does it take until only one number is left?
5. Where should the next guess go to make that happen?

## Traps

- **Leaving out the top number.** Ask whether the secret can be n itself. Let them run `top-pick`.
- **Mixing up the replies.** Ask which side of the guess the secret is on after a reply of -1. Let them run `fifty-first`.

## Prerequisites

- Binary search on a sorted range.
- Reading a reply that has three answers, and what each one means for the range.
