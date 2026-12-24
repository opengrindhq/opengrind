## Pattern

Binary search on the numbers 1 to n. Keep the range of numbers still possible, and guess its middle.

## Key insight

A reply says which side of the guess the secret is on, so a wrong guess rules out itself and the whole other side. Guess the middle, and at least half of the numbers are gone whichever reply comes.

## Questions that lead there

1. Show `question`. If a guess gets -1, is the secret higher or lower than the guess?
2. How would you find the secret with no cleverness at all? Show `in-order`, then step through it.
3. How many numbers does each wrong guess rule out? How many guesses could that take when n is two billion?
4. Suppose your first guess, out of 12, is 2. How many numbers are left if it is too high, and if it is too low? Show `which-guess` up to the early guess.
5. You can't choose the reply. Which first guess leaves the fewest numbers after the worse reply? Then show the middle guess.
6. After a reply of -1, which numbers are still possible? Is the guess itself one of them?
7. So what do you guess next, and after that? Show `middle-guess`, then step through it.
8. About how many guesses does that take when n is two billion?

## Traps

- **Leaving out the top number.** Ask: "Can the secret be n itself?" Let them run `top-pick`, then show top-left-out and step through it.
- **Mixing up the replies.** Ask which side of the guess the secret is on after a reply of -1. Let them run `fifty-first`.
- **Moving the low end onto the guess.** Ask what the next guess is when 1 and 2 are left and the guess of 1 is too low. Let them run `two-high`.
- **Adding the two ends directly.** With 32-bit integers in C++ and Java, the sum can overflow. Ask what `lo + hi` is before the first guess, when n is the largest it can be. Let them run `largest-top`.

## Prerequisites

- A loop that keeps a low and a high end and moves one of them on each pass.
- Reading a reply with three possible values, and what each one means.
