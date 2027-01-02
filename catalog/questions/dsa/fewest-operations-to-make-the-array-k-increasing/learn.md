## Pattern

Split the array into `k` independent chains, then find the longest non-decreasing subsequence of each one, with a binary search over the smallest end for each count.

## Key insight

The rule only compares positions `k` apart, so each chain is solved alone. In a chain, the fewest changes is its length minus the most values that can stay without going down. For each number kept, only the smallest last value matters: whatever can follow a higher end can follow a lower one.

## Questions that lead there

1. Show `question`. Which values does the rule compare when `k` is 2? Which pair breaks it?
2. Start at position 0 and keep jumping `k` places. Which values do you meet? Does changing one of them ever matter to a value you didn't meet?
3. Show `chains`, then step through it. How many chains are there for any `k`?
4. In one chain, some values stay and the rest change. What must be true of the ones that stay? Can the others always be filled in?
5. So what do we want the most of? If this value is the last one kept, which earlier values could be kept before it?
6. Show `every-earlier`, then step through it. Before each step, ask which cells will be green and what `best` will be.
7. How many looks is that for 100,000 values when `k` is 1?
8. Two values can be kept so far, finishing on 7 or on 5. Which would you rather have, and why?
9. So keep one end for each count. Show `ends`, then step through it. Before each step, ask which end `x` replaces, or whether it adds one.
10. When `ends` reads 2, 6, can those two be kept together? Why is the count still right?

## Traps

- **Treating equal values as a break.** Ask whether 3, 3 breaks the rule, and which end an equal value should replace. Let them run `equal-run-trap`.
- **Counting the drops.** Ask what happens to the next value after one is raised. Let them run `example-3`.
- **Keeping each value that is not below the last one kept.** Ask whether skipping a big value leaves more room. Let them run `example-3`, where it keeps 7 and loses 5 and 6.
- **Treating the whole array as one chain.** Ask which values the rule compares. Let them run `repeats-k2`.

## Prerequisites

- Arrays, and stepping through positions `k` at a time.
- Binary search for the first item bigger than a value, in a sorted list.
- Helpful: Longest Increasing Subsequence, the same search with a strict rule.
