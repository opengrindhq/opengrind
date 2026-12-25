## Pattern

A formula found by asking what one move can do at best, then using that move every time. This is a small greedy argument.

## Key insight

Follow the gap between `x` and `num`, not the two numbers. The best move brings `x` down and `num` up, so the gap shrinks by 2. With `t` moves, the widest gap that can reach 0 is `2t`, so the largest `x` is `num + 2 * t`.

## Questions that lead there

1. What must be true of the gap between `x` and `num` when they are equal? (Show `question`.)
2. How many ways can one move go, and what does each do to the gap? (Show `ways`, then step through it.)
3. Which way is worth using, and can any move do better?
4. With `t` of those moves, how wide can the gap be at the start? (Ask first, then show `meet` and step until they meet.)
5. What happens if `x` starts one larger? (Show `high`, and ask for the last gap before showing it.)

## Traps

- **Counting 1 for each move.** This returns `num + t`. Ask: "If x is 8 and num is 7, does one move make them equal?" They swap places and don't meet. Let them run `one-move`: the answer is 9, not 8.
- **Keeping num inside the input range.** Ask: "Do the limits on the input also limit the numbers while they move?" Let them run `big-num-one-move`: the answer is 52, not 50. The last picture of the solution shows why.

## Prerequisites

- Adding, subtracting and multiplying integers.
- The distance between two numbers on a number line.
