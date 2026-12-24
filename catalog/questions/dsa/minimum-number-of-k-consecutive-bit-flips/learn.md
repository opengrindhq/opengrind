## Pattern

A greedy scan from left to right, with a sliding window that remembers only whether an odd or even number of flips cover the current bit.

## Key insight

Once everything to the left is settled, only the block starting at a position can still change it, so every flip is forced. To read a bit, we need only the parity of the flips over it. That parity changes only when a flip starts or ends.

## Questions that lead there

1. Show `question`. Which blocks can change the bit at position 0?
2. So if that bit is 0, do we have a choice? And if it is 1?
3. Position 0 is settled. Which blocks can we still use to fix position 1?
4. Show `write-out`, then step through it. Why does each grey bit stay as it is?
5. Could a different set of flips, or a smaller one, also work?
6. Show `no-room`, then step through it. Why is there no way out at the last position?
7. Look at `write-out` again. How many bits did each flip rewrite? What if `k` is 20,000?
8. Two flips cover the same bit. What does it read? What about three?
9. Show `bars`, then step through it. Before each step, count the bars in the column and say what the bit reads.
10. Moving one position right, which flips can start or stop covering us?
11. What is the least we need to carry along? Show `carry`, then step through it.

## Traps

- **Refusing the last block that fits.** When i + k equals n, the block fits exactly. Let them run `last-window-needed`.
- **Skipping a 0 that can't be flipped.** Ask whether the goal is still met. Let them run `two-elements-no-answer`.
- **Never ending a flip.** Ask how far a flip reaches. Let them run `back-to-back-windows`.
- **Ending a flip one position late.** The flip that started k places back is already over. Let them run `two-disjoint-flips`.
- **Rewriting every bit of every flip.** It is correct but slow. Let them run `large-dense-flips`.

## Prerequisites

- Arrays and a single pass over them.
- XOR on bits: combining with 1 turns a bit over, and combining with 0 leaves it.
