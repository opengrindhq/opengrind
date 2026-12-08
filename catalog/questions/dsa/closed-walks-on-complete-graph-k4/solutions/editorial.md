## Try every walk

From O, each step has three choices. Trying all of them and counting the walks that end at O is correct. But there are 3 to the power n walks in total, so it blows up: for n = 20 that is over 3 billion. O(3^n) time, and O(n) space for the recursion.

## Keep two counts

X, Y and Z look the same from O, and nothing distinguishes one from another. So after any number of steps, the walks standing at X equal the walks standing at Y, and equal the walks standing at Z. Keep two numbers instead of four: `at_o`, the walks now at O, and `at_other`, the walks now at one particular vertex among X, Y and Z.

One step changes them:

- To reach O, the walk must come from X, Y or Z, so `at_o` becomes 3 times `at_other`.
- To reach X, the walk comes from O, Y or Z, so `at_other` becomes `at_o` plus 2 times `at_other`.

Walk through n = 4, starting from (1, 0):

| Step | Walks at O | Walks at one other vertex |
|---|---|---|
| 0 | 1 | 0 |
| 1 | 0 | 1 |
| 2 | 3 | 2 |
| 3 | 6 | 7 |
| 4 | 21 | 20 |

The answer for n = 4 is the count at O after step 4: 21.

Each step does constant work, so the whole run is O(n) time with O(1) space. Reducing modulo 1000000007 after each step keeps every number small.
