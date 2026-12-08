## Pattern

Build the answer one rod at a time, keeping the best result for each small state instead of every split.

## Key insight

Only two numbers matter for what comes next: how far apart the posts are, and how tall the shorter post is. Two ways to reach the same gap with different shorter-post heights can't both be needed, because the taller shorter post always does at least as well. So keep one best height per gap.

## Questions that lead there

1. How many ways are there to deal 20 rods onto two posts or leave them out?
2. Suppose two splits leave the posts exactly 6 apart. Does the exact height of each post matter for the rest of the rods?
3. What does the shorter post need in order to match the taller one?
4. If the next rod goes on the shorter post, what happens to the gap?
5. Could you store, for each gap, the most the shorter post can hold?
6. After the last rod, which entry tells you the answer?

## Traps

- **Forcing every rod onto a post.** Ask: "Is there always a split that uses every rod?" Let them run `forced-trap`.
- **Biggest rods first.** Ask whether the choice for the big rod is safe before the small rods are known. Let them run `skip-trap`.
- **No equal split at all.** When the posts can never match, there is no entry for gap 0. Ask what to return. Let them run `no-balance`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a table of best results, and copying it from one step to the next.
- Why a greedy choice can fail, at least informally.
