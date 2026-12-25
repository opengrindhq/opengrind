## Pattern

Limit the search to a window: work out how far below `n` an answer can be, then check only the numbers that close.

## Key insight

If `x` lands on `n`, the gap between them is the digit sum of `x`. A digit sum is at most 9 for each digit, and `x` has no more digits than `n`. So every answer sits in a short window just below `n`.

## Questions that lead there

1. Show `question`. The two numbers tried there miss `n`. What is the total of 48? Of 50?
2. How could you find every answer without any trick? How many numbers is that when `n` is a trillion?
3. If `x` lands on `n`, what is the gap between them equal to?
4. How many digits can `x` have, compared with `n`? What is the biggest digit sum with that many digits?
5. So how far below `n` can an answer be? Show `window`, then step through it. Why is it safe to skip the grey cells?
6. In that picture, why do we go on after 91 lands?
7. Would the nine numbers just below `n` be enough? Show `nine-below`, then step through it.
8. How many numbers do we check when `n` is a trillion?

## Traps

- **Checking only nine numbers.** Ask: "How big can the digit sum of a three-digit number be?" Let them run `window-trap`.
- **Stopping at the first answer.** Ask: "Can two numbers have the same total?" Let them run `many-answers-103`.
- **Starting below 1.** Ask where the window starts when n is 2, and whether those numbers are allowed. Let them run `two`: in Python, reading the digits of a negative number crashes. The other languages still pass, since a number below 1 can never land, but the rule is the same: only positive numbers count.
- **Returning an empty list.** Ask what to return when nothing lands. Let them run `example-3`.

## Prerequisites

- Taking a number apart into its decimal digits.
- A loop over a range of numbers.
