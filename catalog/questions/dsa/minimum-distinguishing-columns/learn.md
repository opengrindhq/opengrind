## Pattern

Breadth-first search over the pairs still tied, with each set of pairs kept as a bitmask.

## Key insight

Two sets of positions that leave the same pairs tied are finished by the same positions. So only the ties matter, not how we got there. Check one more position each round, and the first round that leaves no tie gives the fewest.

## Questions that lead there

1. Show `question`. If you check only position 0, which strings look the same?
2. When does a position tell two strings apart? Show `pairs-apart`, then step through it. What must be true of every row for a set of positions to work?
3. How would you find the answer with no cleverness at all? How many sets of four positions are there among 100?
4. What if you kept every position that tells a tied pair apart? Show `keep-helpful`, then step through it. Which position was never needed?
5. Two different sets of positions leave the same pairs tied. Does it matter which one you continue from?
6. Start with every pair tied and check one position. What is left? Show `one-more`, then step through it.
7. Why is it safe to stop the first time nothing is tied?
8. Show `rounds`, and step to the first grey column. What was reached before, and why can we skip it?
9. How would you store the pairs still tied as one number? How does checking a position change it?

## Traps

- **Keeping every position that helps.** Ask: "Once you keep a position, can a later one make it unnecessary?" Let them run `first-fit-trap`.
- **Counting codes.** Ask: "Two positions give four codes. Do four strings always get four different ones?" Let them run `log-trap`.
- **A 32-bit number for the pairs.** Ask: "How many pairs do ten strings make?" Let them run `ten-five` in a language with fixed-size integers.
- **Continuing again from ties already reached.** The answer is still right, but the same work repeats. Ask what would happen to the grey columns of the last picture.

## Prerequisites

- Breadth-first search, one round at a time.
- Bits of an integer: a set of pairs as one number, and clearing bits with `s & ~m`.
