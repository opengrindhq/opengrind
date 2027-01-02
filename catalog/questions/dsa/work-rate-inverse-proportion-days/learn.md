## Pattern

Find the total that stays the same, then divide it by the new rate.

## Key insight

The job is the same number of worker-days for any crew. A worker-day is the work one worker does in one day. Multiply the old crew by its days to get the total work, then divide by the size of the new crew. Keep the fraction.

## Questions that lead there

1. Show `question`. The job is the same for both crews. Should the smaller crew need more days or fewer?
2. Call the work one worker does in one day a box. How many boxes do 3 workers do in one day? Show `same-work` at its first step.
3. How many boxes is the whole job? Step once more. Does that number change when another crew does the job?
4. How many boxes can 2 workers do in a day? Step to the new crew's first day, then to its last full day.
5. One box is left for two workers. How much of a day do they need? Step to the end of `same-work`.
6. Working day by day can take 100 million steps. Which single sum gives the same answer?
7. Now 10 workers take over from 5, who needed 4 days. Someone says 8 days. How can we check that by counting boxes? Show `wrong-way`, then step through it.
8. Two workers take 3 days. Can 7 workers finish before the first day ends? Show `part-day`, then step through it.

## Traps

- **Turning the ratio upside down.** Ask whether 10 workers can need more days than 5. Let them run `example-1`.
- **Using integer division.** Ask what 6 worker-days shared by 7 workers gives. Let them run `fractional-days`.
- **Rounding to a whole day.** Ask what happens to the half day in 7.5. Let them run `example-2`.

## Prerequisites

- Multiplication and division.
- The difference between integer division and decimal division in your language.
