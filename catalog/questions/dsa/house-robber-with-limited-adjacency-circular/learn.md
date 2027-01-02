## Pattern

Dynamic programming along a row, with a circle turned into straight rows by settling one position first.

## Key insight

The circle differs from a straight row only where the last position touches the first. Settle position 0: out, alone, paired with the next position, or paired with the last. Its neighbours are then settled too, and the free positions form a straight row. On that row, the best totals need only two facts: whether the pair is used, and how long the run ending here is.

## Questions that lead there

1. Show `question`. Which positions touch position 0? If 5 and 0 are both chosen, what else must stay out?
2. How would you check every set of positions? How many sets are there for 100,000 positions?
3. Suppose the values stood in a straight row. Before choosing the next value, what must you know about the positions behind it?
4. So how many ways can a choice stand at one position? Show `row-trap`, then step through it. At each step, ask which earlier total each new one adds to.
5. Before the last step, ask which positions the row's best total takes. Is that allowed on the circle?
6. Where exactly does the straight row go wrong? Which position could we settle first to fix it?
7. Name every allowed way to treat position 0. In each, which positions must stay out?
8. Show `four-cases`, then step through it. At each step, ask whether the free row may still hold a pair.
9. Why can no allowed choice fall outside these four cases?

## Traps

- **Solving the circle as a straight row.** Ask whether the first and last positions touch. Let them run `wrap-trap`.
- **Forgetting the pair across the wrap.** Ask who else position 0 can pair with. Let them run `wrap-pair`.
- **Always leaving position 0 out.** Ask whether the best choice could need it. Let them run `example-4`.
- **Letting a run grow to three.** Once 0 and 1 are chosen, ask whether 2 may be. Let them run `falling-six`.
- **Allowing a second pair.** Once 5 and 0 are the pair, ask whether the free row may hold one too. Let them run `example-4`.

## Prerequisites

- The straight-row house robber problem, where no two neighbours are both taken.
- Splitting a problem into cases that together cover every answer.
