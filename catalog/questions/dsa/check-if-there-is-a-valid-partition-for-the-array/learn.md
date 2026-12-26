## Pattern

Cut an array into short pieces by looking at the last piece, and fill a box for each number of first values from the boxes before it.

## Key insight

A piece has two values or three. So the first `k` values can be cut only if a pair ends there and the first `k - 2` can be cut, or a triple ends there and the first `k - 3` can be cut. Keep a box, true or false, for each `k`, and fill them from the front.

## Questions that lead there

1. Show `question`. How long can a piece be, and what are the three kinds?
2. Stand at the front of four twos. Which pieces fit there? Can you tell which one is right?
3. If one choice fails, what must you have kept to try the other? Show `search`, then step through it.
4. Can two different cuts lead to the same start? Show `repeat`, one step at a time. What work is done twice?
5. Look at the last piece instead of the first. How many values can it have, and what must be true of the values before it?
6. What should the box for no values say, and the box for one value?
7. A pair ends here. Is that enough for the box to be true? Show `boxes`, then step to box 4.
8. Why is there never a reason to look back further than three boxes?
9. Which box is the answer?
10. What if you always take a triple when one fits, and never go back? Try it on four twos, then show `greedy`.

## Traps

- **Taking a triple whenever one fits.** Ask: "If the first three make a good piece, can the rest always be cut?" Let them run `greedy-trap`. The same mistake fails on `greedy-trap-two`.
- **A triple that only goes up.** Ask: "Is 1, 3, 5 a rising triple?" Let them run `loose-run-trap`.
- **Steps of one in either direction.** Ask: "Which way must the third value go?" Let them run `up-then-down`.
- **A good last piece, with nothing asked about the values before it.** Ask: "In 1, 2, 3, 4 the last three are a rising triple. What happens to the 1?" Let them run `rising-no-answer`.
- **Trying every cut with nothing kept.** Ask: "How often does the search come back to the same start in a long row of ones?" Let them run `ones-then-three`.

## Prerequisites

- Reading an array by position, and looking back a fixed number of places.
- Filling a list of true or false values in order.
