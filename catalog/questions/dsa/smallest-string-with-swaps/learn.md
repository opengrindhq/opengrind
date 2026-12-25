## Pattern

Pairs that share positions link them into groups. Find the groups first, then settle each group as a whole.

## Key insight

Positions linked by pairs, directly or through others, can hold their letters in any order. So the smallest string sorts each group's letters and puts them back into that group's positions from left to right. Union-find gives the groups without trying a single trade.

## Questions that lead there

1. Show `question`. Take the pair 1–4 alone. What is the best you can do with its two letters?
2. Positions 0, 3 and 5 share pairs. Can the letter at 0 reach position 5? Can the letter at 2 go anywhere?
3. How could you find the answer with no cleverness at all? Show `every-string`, then step through it.
4. How many strings turned up from three letters? How many would ten linked positions with different letters give?
5. What if you only trade when it helps right now? Show `stuck`, then step through it. Which trades would have led to `abc`?
6. In `every-string`, no pair joins positions 1 and 2. Were any orders of the letters missing? What does that say about linked positions?
7. So what do you need to know about the pairs, if not which trades to make?
8. How do you find the groups when the pairs come one at a time? Show `join`, then step through it.
9. On the last step of `join`, why does nothing join?
10. Once a group is known, which letter goes in its earliest position, and why? Show `refill`, then step through it.

## Traps

- **Trading only when it helps right now.** Ask whether a trade that looks worse can set up a better one. Let them run `hub-trap`.
- **Going through the pairs once.** Ask what happens when a later pair brings a small letter to an earlier pair. Let them run `order-trap`.
- **Sorting the whole string.** Ask which letters can cross between two groups that share no pair. Let them run `two-blocks`.
- **Joining the two ends, not their roots.** Ask what happens to position 1 when position 0 gets a second parent. Let them run `hub-trap`.
- **Filling a group's positions in the order the pairs name them.** The letters are sorted, so the positions must go left to right too. Let them run `unordered-pairs`.

## Prerequisites

- Following a chain of parents until it stops at a root.
- Sorting a few letters and writing them back.
