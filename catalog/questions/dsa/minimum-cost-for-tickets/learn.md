## Pattern

Dynamic programming over days. Work out the cheapest cost up to each day, from costs already worked out for earlier days.

## Key insight

Some pass must cover today, and it can be timed to end today. Then the days before it are a smaller question that is already answered, 1, 7 or 30 days back.

## Questions that lead there

1. Show `question`. How would you cover these five days? How do you know nothing is cheaper?
2. Would you buy the pass with the lowest price per travel day? Can you find days where that costs more?
3. If you tried every pass at every uncovered day, what would you work out again and again?
4. Think only of the days up to today. Some pass covers today. Could you always time it to end today?
5. If a seven-day pass ends on day 10, which days are left to pay for? What do they cost?
6. What does a day with no travel cost?
7. Show `day-by-day` and step through it. At each step, what are the three sums, and which one wins?
8. At day 9, why does the seven-day pass win when it lost on day 8? What happens to the one-day passes bought before?
9. What if seven days back is before the year starts?

## Traps

- **Ignoring the week pass.** Ask: "Seven travel days in a row. What is the cheapest way to cover them?" Let them run `week-trap`.
- **Buying the best price per travel day.** Ask: "The thirty-day pass looks best on day 1. What do two shorter passes cost?" Let them run `rate-greedy-trap`.
- **Dropping a pass that reaches back before day 1.** It is still for sale, and it may be the cheapest. Let them run `lone-cheap-week`.
- **Looking back one day too few.** A seven-day pass ending today leaves the days up to 7 back, not 6. Let them run `example-2`.
- **Charging for days with no travel.** They repeat the cost before them. Let them run `wide-gaps`.

## Prerequisites

- Lists and positions in them.
- Building a total from smaller totals already known.
