## Pattern

Keep a summary that a small change can only disturb in a few places. Here it is the lengths of the alternating stretches, held in Fenwick trees so that sums and changes are both quick.

## Key insight

Two neighbours that match cut the ring. Every tile of a long enough stretch starts a group, except its last `size - 1`, so only the lengths matter. One colour change flips at most two cuts, and each flip changes at most three lengths.

## Questions that lead there

1. Show `question`. After tile 0 changes, which starting tiles give a group of 4?
2. How would you count once, with no cleverness? Show `slide-round`, then step through it. Which starts fail, and what do they have in common?
3. What does that cost for 50,000 counts on 50,000 tiles?
4. If you cut the ring at every matching pair, what is true inside a stretch?
5. A stretch has 5 tiles. How many groups of 4 start in it? How many of 3?
6. Does it matter where the stretch is? So what is the least we need to remember? Show `sum-by-length`, then step through it. Before each count, ask for the sum.
7. One tile changes colour. How many pairs can change? Show `flip-a-cut`, then step through it. Before each step, ask which stretch splits or which two join.
8. What if there is only one cut? What if there is none?
9. Which two parts are still slow when the ring is long?
10. How can we add up the short lengths without visiting each one? Show `length-blocks`, then step through it. Before each change, ask which blocks cover the length.
11. If you know that two cuts lie before a tile, which number is the next cut ahead? Show `find-cut` one stage at a time.

## Traps

- **Reading the ring as a line.** Ask: "What is next to the last tile?" Let them run `wrap-trap`: it gives 1, not 2.
- **Answering 0 when there are no cuts.** Every start gives a group then. Let them run `min-ring`: it gives 0, not 4.
- **Giving a single cut no stretch.** One cut leaves one stretch as long as the ring. Let them run `seven-tiles-one-query`: it gives 0, not 5.
- **Checking only the pair after the changed tile.** The pair before it can change too. Let them run `update-closes-the-ring`: it gives 3, not 6.
- **Keeping the old stretch after a split.** Ask what happened to the stretch that was cut. Let them run `eight-tiles-two-changes`: the second answer comes out as 0, not 3.
- **Flipping the colour instead of setting it.** A change may set the colour a tile already has. Let them run `same-colour-update`: it gives 0, not 3.

## Prerequisites

- Sliding a window along a list.
- Wrapping an index round a ring with a remainder.
- Fenwick trees, or at least prefix sums and why one change spoils many of them.
