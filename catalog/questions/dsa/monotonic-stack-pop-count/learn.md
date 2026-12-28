## Pattern

A monotonic stack: each new pulse removes the tops it is at least as strong as, then goes on top. The work is counted per pulse, not per arrival.

## Key insight

Each pulse goes on the stack once and comes off at most once. So all the removals together are fewer than the pulses, even though one pulse can remove many.

## Questions that lead there

1. Show `question`. The first two pulses arrive. What is on the stack now?
2. The next pulse is a 2, and then another 2. What does the second one do to the first?
3. Then a 4 arrives. Which pulses does it remove, and where does it stop?
4. Show `one-at-a-time`, then step through it. Before each step, ask what comes off next.
5. Look at the stack at any step. What order are the strengths in, from bottom to top? Why must that be so?
6. So when the top is stronger than the new pulse, do we need to look below it?
7. One pulse can remove many others. Does that make the whole run slow? How many times can the same pulse be removed?
8. Show `two-places`, then step through it. What do the two rows add up to at each pulse?
9. If you knew how many pulses were left at the end, could you tell the count?
10. What if we removed only strictly weaker pulses? Show `equal-stays`, then step through it.

## Traps

- **Removing only strictly weaker pulses.** Ask what the rule says about an equal pulse on top. Let them run `equal-pair-trap`.
- **Removing one pulse and moving on.** An "if" in place of the "while" takes off one pulse at most. Ask what the 4 does after its first removal. Let them run `example-1`.
- **Looking at the top of an empty stack.** Ask what the very first pulse finds there. Let them run `single-pulse`.
- **Calling it quadratic.** There is a loop inside a loop. Ask how many times one pulse can come off in the whole run.

## Prerequisites

- Using a stack: push, pop and look at the top.
- Adding up work over a whole run, not one pass at a time.
