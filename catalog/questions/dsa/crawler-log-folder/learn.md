## Pattern

A running count that goes up and down with each step, and never drops below its starting value.

## Key insight

Only the depth matters. A name adds one, an up move takes one away unless you are already at the top, and a stay-put move does nothing. One number is enough.

## Questions that lead there

1. After the moves `d1/` and `../`, where is the user? What about after one more `../`?
2. Which move leaves the user exactly where they were?
3. What is the number that matters at the end, and what does it count?
4. If you go through the logs once, what do you need to remember at each step?
5. What should the number do when it is already zero and an up move comes along?

## Traps

- **Going above the main folder.** Ask: "Can a folder sit above the main folder?" Let them run `root-trap`.
- **Counting the stay-put move.** Ask what changes after `./`. Let them run `dot-trap`.
- **Forgetting the top.** Ask what happens to the answer when a log stays on the main folder for a long run of up moves. Let them run `stays-at-root`.

## Prerequisites

- Reading a list of strings in order.
- Keeping a running count and a simple clamp at zero.
