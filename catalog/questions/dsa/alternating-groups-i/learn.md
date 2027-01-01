## Pattern

One pass over a ring, where each tile looks at its two neighbours and the positions wrap round at the ends.

## Key insight

Each group has exactly one middle tile, so counting groups means counting tiles that differ from both sides. Wrapping the position with `% n` gives the first and last tiles the same rule as the rest.

## Questions that lead there

1. Show `question`. Pick any tile. What must be true for it to be the middle of an alternating group?
2. How many groups does a ring of 5 tiles have to check, and why not 3?
3. Written as a list, which tiles are missing a neighbour? Who are their neighbours on the ring?
4. How could you change the list so that every tile has a box on each side? Show `pad-ends`, then step through it.
5. Why are the blue boxes never a middle?
6. What did that cost in space, and what did the copies tell us that we didn't already have?
7. You are on tile `i` of `n`. How do you write the position of the next tile so that it is 0 after the last one?
8. And the position before tile 0? What does `(0 - 1) % n` give in your language?
9. Show `ring-walk`, then step through it. Which link do the first and last steps share?
10. What if the loop ran only from the second tile to the second to last? Show `never-the-ends`, then step through it.

## Traps

- **Reading the ring as a line.** Ask: "Which tiles were never the middle?" Let them run `wrap-group`.
- **A position of -1.** In JavaScript `(0 - 1) % n` is -1, and reading it gives undefined, which differs from every color. Let them run `example-2`.
- **Accepting one different side.** Ask whether 1, 1, 0 has a middle that differs from both sides. Let them run `example-2`.

## Prerequisites

- Arrays and a single pass over them.
- The remainder operator, `%`.
