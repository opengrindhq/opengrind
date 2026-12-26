## Pattern

Halving: follow one position down to a shorter string each round, in place of building every string.

## Key insight

The left half is a copy of the string before it. The right half is that left half backwards and flipped. So each bit is a known middle, or comes from one bit of a shorter string. All we keep is whether the answer is the bit where we stand or its opposite.

## Questions that lead there

1. Show `question`. How is T3 made from T2?
2. Show `build`, then step through it. How many bits did we write to read one?
3. How long is T20?
4. Which bit of Tn do you know without building anything?
5. If k is in the left half, where is the same bit in the string before it?
6. The first bit after the middle: which bit of the left half does it come from? And the last bit of the string?
7. So where is the partner of position 10 in T4? What is the rule for any k in the right half?
8. Show `walk-to-middle`. We don't know the partner's bit yet. What can we still say about the answer? Step through it.
9. Two flips on the way: what do they do together?
10. What if the walk never meets a middle? Show `walk-to-first`, then step through it.
11. What goes wrong if we read the right half forwards? Show `forward`, then step through it.
12. How many steps does the walk take for n = 20?

## Traps

- **Forgetting the flip.** Ask: "Does the partner hold the same bit, or the opposite?" Let them run `second-half-first`.
- **Reading the right half forwards.** Ask which bit of the left half the first bit after the middle comes from. Let them run `mirror-check`.
- **Returning 1 at every middle.** Ask what flipped says when the walk stops there. Let them run `n10-right`.

## Prerequisites

- Powers of two, and flipping a bit.
- A loop that makes a problem smaller at each step.
- A true or false variable that toggles, like `flipped`.
