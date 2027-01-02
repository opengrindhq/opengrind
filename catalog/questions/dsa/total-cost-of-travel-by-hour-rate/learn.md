## Pattern

Count the units you pay for, counting a started one as whole. Then split the count where the price changes.

## Key insight

All the hours at one rate cost the same, so there is no need to visit them one by one. Two numbers give the cost: how many hours are paid, and how many of those come after the first `n`.

## Questions that lead there

1. Show `question`. How many hours does this trip pay for, and why is it not two and a half?
2. How would you work out the cost by hand, one hour at a time? When does the price change?
3. Which of those hours cost the same as each other? So what would you need to know, instead of visiting each one?
4. Step through `split`. How many hours get the first rate, and how many get the later one?
5. What does 61 divided by 60 give when the rest is dropped? How many hours should it be? And for 60 minutes?
6. What could you add to the minutes before dividing, so that 61 gives 2 but 60 still gives 1? Try some numbers, then step through `add-59`.
7. What if the trip ends before the first `n` hours are used up? Work out the cost, then step through `inside-first`.

## Traps

- **Dropping the leftover minutes.** Ask: "What do you charge for the minute past the first hour?" Let them run `round-down-trap`, then show the picture of the hour that is not charged.
- **Always adding one hour.** Ask: "What if the trip ends exactly on the hour?" Let them run `example-2`. Dividing and then adding 1 gives 2 hours and a cost of 20, and the answer is 10.
- **Charging for part of an hour.** Ask: "Is half an hour half the price?" Let them run `example-1`. Paying for two and a half hours gives 15.5, and the answer is 17.
- **Using the later rate for the whole trip.** Ask: "Do the first hours get cheaper once you travel longer?" Let them run `example-1`. All 3 hours at 3 give 9, and the answer is 17.
- **Splitting without a check.** Ask: "How many hours come after the first 3 if you only travel 1?" Let them run `example-2`. The count is −2, which makes the cost 22 and not 10.

## Prerequisites

- Integer division, and what is left over.
- An `if` with two branches.
