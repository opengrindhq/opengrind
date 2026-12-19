## Pattern

Dynamic programming along a row, with a ring broken into two rows: take or skip each house, building on the best totals for the houses before it.

## Key insight

The ring adds one pair of neighbours, the first and last houses. No allowed choice takes both, so every allowed choice leaves out the first house or the last. Leaving out one end turns the ring into a straight row. So solve the straight row twice, once without the first house and once without the last, and keep the larger total.

## Questions that lead there

1. Show `question`. Which houses are neighbours? Which pair would a straight row not count as neighbours?
2. If you checked every set of houses, how many sets are there for 100 houses?
3. In a straight row, what are the two choices at each house? What does taking it build on, and what does skipping it keep?
4. Show `row-trap`, then step through it. Before the last step, ask which houses the row's best total takes. Is that allowed in the ring?
5. Can an allowed choice take both the first and the last house? So what must every allowed choice leave out?
6. If the first house is left out, what is left? Do its ends touch? And if the last is left out?
7. Show `two-rows`, then step through it. At each step, ask what take and skip become, and which run is in progress.
8. At the end, which run gave the answer? Would leaving out only the first house have found it?
9. What happens to both runs when there is only one house?

## Traps

- **Ignoring the ring.** Ask whether the first and last houses can both be taken. Let them run `wrap-trap`.
- **Always leaving out the first house.** Ask whether the best choice could need the first house. Let them run `ring-trap`.
- **One house.** Ask what is left after you leave out one end of a single house. Let them run `single-house`.
- **Updating take before skip reads it.** Ask which old values the new skip should compare. Let them run `example-1` and compare each total with a hand check.

## Prerequisites

- The straight-row house robber problem, with its take and skip totals.
- Splitting a problem into cases that together cover every answer.
