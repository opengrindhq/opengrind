## Pattern

Build candidates one letter at a time, and stop growing a candidate the moment it fails.

## Key insight

If a string repeats `k` times, so does every string made of its first letters. So only strings that fit are worth extending, and a string that fails takes everything under it away.

## Questions that lead there

1. Show `question`. Ask the learner to find the two copies of the answer inside `s`. May letters be skipped?
2. Someone hands you a string. How do you check that it repeats `k` times? Why take the earliest letter left each time?
3. Which letters can never be in an answer?
4. `n` is less than 8 times `k`. How long can an answer be?
5. So how could you find the answer with no cleverness at all? Show `every-string`, then step through it.
6. At the last step, look under `aa`. What did we already know before checking `aaa`?
7. If `bab` repeated twice, what could you say about `ba`, and about `b`?
8. So which strings are worth one more letter? Show `grow`, then step through it. At each failure, ask what else can be crossed out.
9. When does the growing stop, and which of the last strings is the answer?

## Traps

- **Counting letters instead of checking order.** Ask: "Does an a come between the two copies of b?" Let them run `order-trap`.
- **Keeping the first of the longest strings.** ab and ba tie, and the later one wins. Let them run `example-4`, then `mixed-ten`.
- **Starting the second copy from the front of s again.** The next copy must begin after the last letter of the one before. Let them run `two-same`, where this returns yy.
- **Looking for the copies as one unbroken piece.** Letters may be skipped. Let them run `example-4`.

## Prerequisites

- What a subsequence is, and checking one with a single left-to-right read.
- Building strings by adding one letter at a time.
