## Pattern

Most items that add up to an exact total, where each item can be used again. Solve every smaller total once, from small to large.

## Key insight

The most pieces for a length is one plus the most for what is left after one cut. Only the length left matters, not the cuts that led to it, so each length needs solving only once.

## Questions that lead there

1. Show `question`. Which pieces would you cut from this rod, and what goes wrong if you start with the longest?
2. If no piece is sure to be right, what do you have to try?
3. Show `one-cut`. After one piece comes off, what question is left?
4. Show `tries` and step through it. At each step, what does the length left make, and what does this piece add?
5. What does it mean when a box is red? Which length that can be cut is worked out twice?
6. How many different lengths can ever be left on a rod of length `n`?
7. Show `boxes` and step through it. Which boxes does each new box read? Why are they always final by then?
8. What happens when a piece leads back to a crossed-out box?
9. Why must the box for length 0 say 0?

## Traps

- **Longest piece first.** It uses up the rod in too few cuts, or gets stuck. Let them run `greedy-trap`.
- **Shortest piece first.** It can get stuck too. Let them run `greedy-trap-2`.
- **Adding a piece to a dead end.** Minus one plus one is 0, which looks like a real count. Let them run `no-piece-fits`.
- **Starting each count at 0.** A length that can't be cut then looks fine. Let them run `no-exact-odd`.
- **Leaving out a piece exactly as long as the rod.** It leaves 0, which is a finished cut. Let them run `all-equal`.

## Prerequisites

- Recursion, and what its call stack costs.
- Filling a list from left to right using earlier entries.
