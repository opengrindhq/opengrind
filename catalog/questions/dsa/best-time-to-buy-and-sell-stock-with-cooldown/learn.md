## Pattern

Track several best results at once, one for each situation you can be in on a day, and update them as you go.

## Key insight

The cooldown is what makes this hard. After a sale you cannot buy the next day, so "free to buy" and "just sold" are different situations. Keep them apart, and each day only needs yesterday's three values.

## Questions that lead there

1. If there were no cooldown, how would you handle the rises? Is that still right here?
2. On a given day, what can you be doing? Can you list the situations?
3. Which of those situations allows a purchase tomorrow?
4. From the just-sold situation, what happens to the cooldown day, and where do you end up?
5. How many numbers do you need to carry from one day to the next?

## Traps

- **Buying right after a sale.** Let them run `quick-rebuy-trap`. The price drop from 5 to 2 looks like a good buy, but the cooldown forbids it.
- **Thinking the cooldown is two days.** Let them run `two-day-trap`. Ask which day exactly is blocked.
- **Starting the holding value at zero.** Let them run `steady-rise`. Ask what owning a share on day zero should be worth.

## Prerequisites

- Single pass over an array with a running best.
- Dynamic programming over days, at least as a table of best results.
