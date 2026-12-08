## Pattern

Consecutive runs in a sequence: keep the stretches that are long enough. Here the sequence is day numbers, and some are missing.

## Key insight

Take only the busy days, in day order, and count them. Inside one stretch, the day number and the count both go up by one, so their difference stays the same. A quiet or missing day makes the day number jump by more than one while the count goes up by one, so the difference changes. Busy days with the same difference belong together.

## Questions that lead there

1. In the example, which days are busy? Which sit next to each other?
2. Suppose day 4 was never logged, and days 3 and 5 are busy. One stretch or two? What tells you?
3. Number the busy days one, two, three and so on, in day order. What number does day 9 get? And day 10?
4. Put each busy day's number beside its day number. Compare days 2, 3 and 4 with days 6 and 7. What do you notice?
5. How do you keep only the groups with at least three busy days? What happens to a group of two?

## Traps

- **Counting every logged row.** A quiet day then adds to the count, so the stretches beside it join. Ask: "Across a quiet day, how far do your number and the day number move?" Run `only-pairs`.
- **Counting by row position.** A missing day is not a row, so the stretch looks unbroken. Ask: "What is day 5's position when day 4 has no row?" Run `gap-breaks-run`.
- **Testing for more than 100.** Ask: "Is a day with exactly 100 visitors busy?" Run `boundary-100`.
- **Letting an empty count pass.** A check can skip a NULL, such as the smallest count in a stretch, so a broken-counter day sits inside a stretch. Ask: "What does a comparison with an unknown count return?" Run `null-day`.
- **Checking only forward.** The candidate asks whether a day starts a block of three busy days, so the last two days of a stretch fall out. Ask: "In a stretch of seven busy days, which days start a block of three?" Run `whole-run`.

## Prerequisites

- Grouping rows with GROUP BY and filtering groups with HAVING.
- Window functions, and how ORDER BY inside OVER numbers rows.
- How a comparison with NULL behaves.
