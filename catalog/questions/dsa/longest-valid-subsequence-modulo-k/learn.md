## Pattern

Dynamic programming over the last remainder: fix the target remainder, then keep the longest chain that ends on each remainder.

## Key insight

For a fixed target, what can follow a chain depends only on the remainder of its last value. So one length for each remainder is enough, and each value reads exactly one of them.

## Questions that lead there

1. Show `question`. Pick any two neighbors in the subsequence. What must be true of every other two?
2. We don't know which remainder the sums share. How many possibilities are there, and what if we try them one at a time?
3. Call a subsequence that fits the target a chain. For one target, how would you find the longest chain ending at a given value? Show `every-earlier`, then step through it.
4. How many looks back is that for 1,000 values and 1,000 targets?
5. The target is 2, `k` is 3, and a value leaves 0. What must the value before it leave?
6. Two chains end on the same remainder, one of length 4 and one of length 2. Can the shorter one ever be continued in a way the longer one can't?
7. So what is the least you need to remember about everything seen so far?
8. Show `one-box`, then step through it. At each step, ask which box the value reads before you show it.
9. At target 2, 7 leaves 1 and must follow a value that also leaves 1. Is that a problem?
10. What should happen to the boxes when the target changes?

## Traps

- **Wanting every value to leave the same remainder.** Ask: "Is the rule about the values, or about their sums?" Let them run `one-target-only`.
- **Always starting at the first value.** Ask whether the longest chain has to use it. Let them run `example-3`.
- **Carrying the boxes from one target to the next.** Ask what a length in the box was counting. Let them run `example-4`: the answer comes out larger than the list.
- **Looking up target + remainder.** Ask them to add the two remainders and check what the sum leaves. Let them run `example-2`.
- **Writing a box before reading it.** When a value must follow its own remainder, it then counts itself twice. Let them run `all-equal-values`.

## Prerequisites

- Remainders, and that a sum's remainder depends only on the remainders of its two parts.
- The longest increasing subsequence idea: the best answer ending at each position.
