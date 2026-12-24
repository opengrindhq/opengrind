## Pattern

Split the value into one part per point, then keep the best earlier part in reach with a monotonic deque.

## Key insight

The points are in order of `x`, so a pair is worth `(y - x)` of its earlier point plus `(y + x)` of its later one: an early score plus a late score. For a fixed later point, the best partner is the highest early score in reach. Once a newer point has an early score at least as high, the older one is never needed again, because it goes out of reach first. Drop it, and the front of the deque is always the best partner.

## Questions that lead there

1. Show `question`. Which points can the first point pair with, and what is each pair worth?
2. How would you find the best pair with no cleverness at all? Show `every-pair`, then step through it. Why can a row stop at the first point that is too far?
3. How many pairs is that for 100,000 points when `k` is very large?
4. The points are in order of `x`. How can you write the gap without the absolute value?
5. Group what is left by point. What does the earlier point add, and what does the later one add?
6. Stand at one later point. Which part is the same for every partner? So which partner do you want?
7. What could hand you the highest early score without a search? Show `heap`, then step through it. When can you not trust the top?
8. An early score of -3 is waiting when a newer point arrives with a 1. Is there any later point that can reach the -3 but not the 1?
9. So what can you do with the -3? And with a new score that is lower than the one before it?
10. If you always drop the beaten ones, what order are the rest in? Show `deque`, then step through it.
11. How many times can one point go in and come out?

## Traps

- **Only neighbours.** Ask: "Could a point two places back be the better partner?" Let them run `adjacent-trap`.
- **Pairing with a point out of reach.** Ask: "How far back is the point you just read?" Let them run `out-of-window-peak`.
- **Letting only one point go.** Ask: "Could two points go out of reach in the same step?" Let them run `just-out-of-reach`.
- **Leaving out a gap of exactly k.** Ask: "The gap equals the limit. Does the pair count?" Let them run `two-points-exact-gap`.
- **Never dropping beaten points.** Ask: "Is your front the highest, or only the oldest?" Let them run `example-4`.
- **Starting the best at zero.** Ask: "Can every pair be worth less than zero?" Let them run `all-negative`.

## Prerequisites

- A single pass over a list, keeping the best so far.
- A deque, a list that adds and removes at both ends.
- What a heap gives you: the highest item, and the cost of adding and removing.
