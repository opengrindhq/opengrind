## Pattern

One pass over a list, comparing each item with the one before it. What is kept from the item before is only what the next comparison needs.

## Key insight

A pair passes when some digit is in both numbers, wherever it sits. So only which digits a number has matters. Give each of the ten digits a column: equal digits always fill the same column, so a column filled for both numbers is a shared digit. The next pair needs only the number just read, so one pass is enough, and the total grows in the same pass.

## Questions that lead there

1. Show `question`. Which numbers are neighbours here? Does each pair share a digit?
2. How would you check one pair by hand, with no clever idea? How many comparisons is that for two numbers of 10 digits?
3. What if you compare only the digits in the same position? Show `same-position`, then step through it, stopping before the columns. Is the pair 12 and 31 really a failure?
4. So does it matter where a digit sits, or how often it appears? What is left to know about a number? Now show the last step.
5. When you move on to the next number, what do you still need from the ones behind you?
6. Show `walk`, then step through it. Before each step, ask which columns will turn green, and what the total will be.
7. Suppose a pair fails. Is the answer known already? What is still missing? Show `broken-pair`, then step through it.
8. What should happen with an empty list, or a list of one number?

## Traps

- **Comparing position by position.** Ask where the 1 sits in 12 and in 31. Let them run `same-position-trap`.
- **Stopping at the first failed pair.** Ask what the total should hold. Let them run `example-2`.
- **Setting verified again for each pair.** Ask what `[10, 22, 2]` gives, where the first pair fails and the last passes. Let them run `random-ids`.
- **Checking every pair in the list.** Ask whether 12 and 34 are neighbours in `[12, 23, 34]`. Let them run `non-adjacent-trap`.
- **Losing the number 0.** Ask which digits 0 has, and what a loop that stops at 0 finds. Let them run `zeros-match`.
- **Failing a list with no pairs.** Ask which pair of an empty list fails. Let them run `example-3`.

## Prerequisites

- Reading the digits of a number, for example by turning it into text.
- A set: it holds each value once and says quickly whether a value is in it.
