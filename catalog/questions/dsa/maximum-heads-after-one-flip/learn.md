## Pattern

Kadane's algorithm on scores: tails count +1, heads count -1, and one pass keeps the open run's gain and the best gain so far.

## Key insight

A run's gain is its tails minus its heads. Two runs that end at the same coin collect the same later scores, so a front with a gain below zero only holds a run back. Drop it and start fresh.

## Questions that lead there

1. Show `question`. What does flipping one tails do to the number of heads? What about one heads?
2. So how much does flipping a whole run change it? Show `from-first`, then step through it.
3. No run from coin 0 gains a head there. What would you try next? Show `every-start`, then step through it.
4. How many runs is that for 100,000 coins? Which coins did each row score again?
5. Take two runs that end at the same coin. Show `front` one stage at a time. What do the later coins do to the gap between their gains?
6. So when should you drop the coins in front, and when do they cost nothing?
7. What do you need to remember while you walk the row once? Show `walk`, then step through it.
8. At coin 1 in `walk` the gain is exactly 0. Why is it safe to keep the run open?
9. Could a run that starts later, inside the open run, do better?
10. Can the answer ever be lower than the heads you begin with? What should `best` start at?

## Traps

- **Flipping everything.** Ask: "Does flipping every coin always help?" Let them run `flip-all-trap`.
- **Only runs from the first coin.** Ask whether the best run can start later. Let them run `prefix-trap`.
- **Flipping one coin.** Ask why one coin should be the limit. Let them run `flip-one-trap`.
- **Forcing a flip.** This happens if the best gain starts at the first coin's score and is compared before the gain goes back to 0. A row of all heads then loses one. Let them run `all-heads`.
- **Returning the last gain.** The gain can fall after its peak, so the best gain must be kept apart. Let them run `example-1`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running value and a best value at once.
