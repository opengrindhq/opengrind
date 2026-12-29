## Pattern

Interval dynamic programming. Work back from the last merge to decide which stretches can become one number, short stretches first. Then cover the array with the fewest of them.

## Key insight

Merging never changes a sum. So the last merge in a stretch joined two equal halves of that sum, one built from the left part and one from the right. A stretch can become one number exactly when some cut gives two parts with equal sums that can each become one number.

## Questions that lead there

1. Show `question`. After that move, what can happen next?
2. What is the simplest plan? Show `from-the-left`, then step through it. Which merge was the mistake?
3. Could we try every order of moves on 150 equal numbers?
4. If a stretch does end as one number, which number is it? Show `last-merge` with only its ends.
5. What stood there one move earlier? Show the next stage.
6. Which of the first numbers made blue, and which made orange? Could they have mixed? Show the last stage.
7. So what two things must hold for a cut to work?
8. Which stretches do you know the answer for at once, and which should come next? Show `stretches`, then step through it. Before each longer stretch, ask where to cut.
9. Positions 0 to 3 cut into two sums of 3. Why is that box still red?
10. The whole array can't become one number. What do we want from the green stretches now?
11. Show `pieces`, then step through it. For the first three numbers, which last pieces are possible?

## Traps

- **Merging from the left as soon as two match.** Ask which two 1s should merge when there are three. Let them run `stack-trap`.
- **Checking only the sums.** Ask whether both parts can really become one number. Let them run `example-4`.
- **Comparing lengths instead of sums.** Ask what makes two numbers merge. Let them run `example-3`.
- **Leaving out single numbers.** Without them no stretch has a start, and nothing turns green. Let them run `equal-pair`.
- **Filling the table row by row from the top.** Ask what a long stretch reads: its right part sits in a lower row. Go by length. Let them run `all-equal-run`.

## Prerequisites

- Two-dimensional arrays indexed by a start and an end.
- Running totals, to get the sum of a stretch with one subtraction.
- One-dimensional dynamic programming, where an answer for a longer front part uses the shorter ones.
