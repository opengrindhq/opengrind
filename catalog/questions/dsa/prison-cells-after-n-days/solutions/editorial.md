## Simulate every day

Apply the rule once per day, `n` times. Each day looks at eight cells, so one day is a fixed amount of work. The answer is right, but `n` can be a billion. The time is O(n) and the space is O(1). It is far too slow for the largest inputs.

## Skip the repeating loop

The rule is deterministic: the next row depends only on the row before it. With eight cells, the two end cells are empty after day one, so only 64 rows can ever appear from then on. A row must repeat within 65 days.

Keep a record of each row and the day it first appeared. When a row comes back, the rows repeat from there in a loop. The gap between the two days is the loop length. Reduce the days left to fewer than one loop, and simulate only those days. The time is O(1) for eight cells, and the space is O(1) too.

Walk through example 1, `cells = [1,1,0,0,1,0,1,1]` with `n = 1`. On day one, only the cells at index 4 and 5 have matching neighbours, so they fill in. Every other cell becomes empty. The answer is `[0,0,0,0,1,1,0,0]`. The loop approach simulates a single day, then stops at `n`.
