## Pattern

A nearly sorted list where each value only needs to move a little, so a small pool of waiting values is enough.

## Key insight

Every value sits at most `k` places from its sorted spot, so the smallest value not yet output is always among the first `k + 1` unread values. Keep that pool, output its smallest value, then read one more value into the pool.

## Questions that lead there

1. Where could the smallest value of the whole array be sitting? How far from the front can it be?
2. If you look only at the first value, can you be sure it is the smallest? Why not?
3. Look at the first few values. How many must you have read before one of them is surely the smallest of everything left?
4. Once you output the smallest of those values, can any value further along be smaller than it?
5. After each output, how many values must you keep waiting, and how do you find the smallest one quickly?
6. How would you keep that set of waiting values up to date as you read one value and output one value each step?

## Traps

- **Window one short.** The candidate keeps only as many waiting values as k, not k plus one. Ask: how many values must you have read before you know which one is smallest? Let them run `swap-pair-trap`.
- **Repeating the boundary value.** The candidate starts reading one place too early, so a value goes into the pool twice. Ask: which value is already in the pool before the loop starts, and does the loop read it again? Let them run `rising-five`.
- **Forgetting the leftover pool.** The candidate stops reading once the array ends and never outputs what is still waiting. Ask: what is still in the pool when the array runs out? Let them run `falling-six`.

## Prerequisites

- Arrays, and reading them from front to back.
- Priority queues: adding values and removing the smallest one quickly.
- Reading a cost like `O(n log k)` as one pass with a log-sized operation per value.
