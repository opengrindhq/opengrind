## Pattern

Point updates, with one question about the whole list after each. A segment tree keeps a small summary of each stretch, and an update rebuilds only the summaries on one path.

## Key insight

Two neighbouring stretches affect each other only at the cut between them. So a stretch needs four best sums, one for each choice of picking or skipping its first and last value. A join tries the three choices that don't pick both sides of the cut.

## Questions that lead there

1. Show `question`. Forget the updates. How would you find the best sum for one list?
2. While you walk the list, what do you need to know about the value just before?
3. Show `walk-again`, then step through it. What does the second update change, and what gets worked out again?
4. Cut the list in two. Which half's work survives an update?
5. Show `cut` with only the two halves, then the two bests that touch. Why can't we add the two bests?
6. What else must each half tell us? How many numbers is that? Show the rest of `cut`.
7. What are the four numbers for a single value? Which of them are impossible?
8. Can a joined stretch be joined again? Show `build`, then step through it. Where does each kept number come from?
9. One value changes. Which nodes cover it? Show `update`, then step through it.
10. How many joins is that for 50,000 values?

## Traps

- **Picking both sides of the cut.** Ask which two values sit side by side when the halves meet. Let them run `adjacent-pair`.
- **Only even or only odd positions.** Ask whether two picks can have a gap of two values between them. Let them run `alternating-trap`.
- **Extra leaves filled with −∞.** Ask what the top node can still choose if one leaf allows nothing at all. Let them run `example-1`.
- **Forgetting that picking nothing is allowed.** Ask what the best sum is when every value is negative. Let them run `all-negative-updates`.
- **Undoing an update.** Ask whether the next query sees the changed list. Let them run `mix-and-reset`.
- **Sums kept in 32 bits.** Ask how large one best sum gets with 25,000 picks at the limit. In C++ or Java, let them run `all-max-overflow`.

## Prerequisites

- The pick or skip walk for the best sum with no two neighbours, on one list.
- A binary tree stored in a list, with the children of node `k` at `2k` and `2k + 1`.
- Taking a running total modulo a prime.
