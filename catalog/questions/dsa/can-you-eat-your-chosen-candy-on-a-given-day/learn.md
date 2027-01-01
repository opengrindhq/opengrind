## Pattern

Prefix sums, with an overlap check between two ranges for each query.

## Key insight

Number the candies in eating order. A day can land anywhere between the slowest eating and the fastest, and a type covers one stretch. The answer is yes when the two share a candy, and two running totals give the type's stretch.

## Questions that lead there

1. Show `question`. If you eat one candy a day, which candy do you eat on day 3?
2. Show `day-reach` up to the slowest eating. Could any way of eating leave candy 2 for day 3?
3. With a cap of 2, what is the furthest candy you can eat on day 3? Show the fastest eating.
4. Can day 3 land on every candy between those two? Show the last step.
5. Which numbers in the line belong to type 1, if the counts are 2, 3 and 4? How did you get them?
6. So when is the answer to a query yes? Show `add-again`, then step through it.
7. Look at the counts each query reads. What is being added again and again?
8. What could you work out once, before the first query? Show `totals`, then step through it.
9. How many totals does one query need? Show `two-totals`, then step through it.

## Traps

- **Checking only the reach.** Ask: "You must eat every day. Is that type still there?" Let them run `day-past-type`.
- **Using day times the cap as the reach.** Ask how many candies the day itself adds. Let them run `exact-boundary`.
- **Taking the next total as the type's last candy.** It is the first candy of the next type. Let them run `example-3`.
- **Multiplying in 32 bits.** In C++ or Java, the day and the cap can both be 10^9. Let them run `limit-queries-large`.

## Prerequisites

- Arrays and a single pass over them.
- Telling whether two ranges of whole numbers overlap.
