## Pattern

A greedy scan that compares neighbours. When an operation changes a whole tail, look at where the tail begins.

## Key insight

A flip inverts every bit in the tail, so pairs inside it stay equal or stay different. Only the pair where the tail begins changes. So each place where neighbours differ needs a flip of its own.

## Questions that lead there

1. Show `question`. If you flip from the second position, which bits of `s` change?
2. Which operations can change the very first bit? What does that say about a first bit that is wrong?
3. You are at some position and everything to its left is right. This bit is wrong. Where can the next flip start, and why nowhere else? Show `rewrite`, then step through it.
4. How many bits get rewritten in total when `target` is 100,000 bits of `1010…`?
5. In `rewrite`, look at the part of `s` to the right of the settled bits. What do you notice about its values in every row? How much of `s` do we need to remember?
6. Show `one-pair` up to the flip. Compare the signs in the two rows. Which ones changed, and why only there?
7. Step through the rest of `one-pair`. How many signs can one flip change? So how many flips does a string with four differing pairs need, at the very least?
8. What should the first bit be compared with, when nothing stands before it?
9. Show `switch-bars`, then step through it. At each step, say whether a new bar appears before you look.

## Traps

- **Forgetting the zeros before the first bit.** A count of differences inside the string gives 0 for two ones. Ask what the string holds before any flip. Let them run `example-2`, or `single-one` for the shortest case.
- **Counting groups of ones.** Ask what ends a group once it has started. Let them run `example-1`: one group, two flips.
- **Counting two flips for every group of ones.** A group that reaches the end of the string is never closed. Let them run `example-2`: one group, one flip.
- **Counting every one.** A flip changes the whole tail, so neighbouring ones share a flip. Let them run `example-2` here as well.

## Prerequisites

- A single pass over a string.
- Saying why a step is forced: what each other choice would break or miss.
