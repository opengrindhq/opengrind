## Pattern

Fix a pair of digits, sweep the right end, and keep the lowest prefix count difference for each kind of start.

## Key insight

For one pair, a piece's gap is the lead at its end minus the lead at its start. Whether the piece is allowed depends only on odd or even counts at the two cuts. So four numbers, the lowest lead for each kind of start, replace all the starts.

## Questions that lead there

1. Show `question`. Which digits here can be the odd one, and which can be the even one?
2. How would you find the answer with no cleverness at all? Show `every-piece`, then step through it.
3. How many pieces is that for 30,000 digits?
4. How many ordered pairs of digits are there? What gets easier if someone tells you the pair?
5. You know the counts of 2s and 3s before every cut. How do you get the gap of one piece from them?
6. Fix the end of the piece. The 2s in it must be odd and the 3s even. What does that say about the counts before the start?
7. Two starts are of the same kind. Which one would you keep, and could you ever want the other? Show `one-pair`, then step through it.
8. Why is a start filed only when it is `k` digits back?
9. The sweep found 3, but the answer is 5. What was wrong with the pair? Show `all-pairs`, then step through it.

## Traps

- **Looking only at pieces of exactly k digits.** Ask whether a longer piece can do better. Let them run `exact-window-trap`.
- **Keeping one lowest lead for every start.** Ask which counts the piece really holds. Let them run `example-2`.
- **Filing a start too early.** Ask how long the shortest piece is that the code can take. Let them run `whole-string-gap`.
- **Leaving out digits that never appear.** Ask what the count of a missing digit is, and whether that is odd or even. Let them run `all-same-digit`.
- **Guessing the pair from the whole string.** Let them run `example-4`.

## Prerequisites

- Prefix counts: how many times a digit appears before each position.
- Odd minus odd and even minus even are even; the mixed cases are odd.
- Keeping the lowest value seen so far while one end moves on.
