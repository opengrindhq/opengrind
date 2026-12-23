## Pattern

Binary search on the answer: try a day, count the bouquets it gives, and rule out every day on one side of it.

## Key insight

Bushes stay in bloom, so a day with enough bouquets means every later day has enough too. The days split once, into too early and late enough, and one try in the middle settles a whole side.

## Questions that lead there

1. Show `question`. Which bushes are in bloom on day 6? Which of them are neighbours?
2. When can you say -1 without looking at a single day? Why does every other row have an answer?
3. Pick one day. How would you count its bouquets in one pass? Show `one-day`, then step through it.
4. Four bushes are in bloom there on day 3, and two pairs need four. Why is day 3 still too early?
5. With no cleverness at all, how would you find the earliest day? Show `try-each`, then step through it.
6. How many days could that try when bloom days go up to a billion?
7. You can make a bouquet on day 6. Can you still make it on day 7? Show `only-more`, one stage at a time.
8. You try one day and it has enough. Which days are settled? What if it has too few?
9. Which day should you try first? Show `halve-days`, then step through it.
10. When `mid` has enough, why does `high` move onto `mid` and not below it?

## Traps

- **Taking the earliest blooms.** Ask: "Do the first bushes to bloom stand next to each other?" Let them run `scattered-trap`.
- **One bouquet per run.** Ask: "How many bouquets of three can six bushes in a row make?" Let them run `long-run-trap`.
- **Moving high below a mid that has enough.** Ask what happens if mid was the answer. Let them run `example-1`, where the second try, day 9, is the answer.
- **A product too big for 32 bits.** Ask how large m times k can get, and what a wrapped product does to the -1 check. Let them run `large-overflow`.

## Prerequisites

- Counting runs in a row with one pass.
- Binary search on a sorted list.
