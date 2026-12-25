## Pattern

A running minimum: walk the days once, carry the cheapest departure so far, and add each day's return to it.

## Key insight

Once the return day is fixed, the return adds the same cost whichever day we leave. So the only departure worth taking is the cheapest one before that day, and one variable can carry it as the return day moves right.

## Questions that lead there

1. Show `question`. Which days may go with a return on day 2?
2. How would you find the cheapest trip with no cleverness at all? Show `every-trip`, then step through it.
3. How many trips is that for 100,000 days?
4. Now fix the return day. Which departures are allowed, and which one would you take? Show `fixed-return`.
5. When the return day moves one step right, how many new departures become allowed?
6. So what must we remember from the days we have passed?
7. On each day, which comes first: adding today's return, or comparing today's departure? Show `one-walk`, then step through it.
8. In that walk, why can a crossed-out trip never win?
9. What goes wrong if we compare first? Show `same-day`.
10. Would it be enough to fix the cheapest departure and look after it? Show `shortcuts`.
11. Could we fix the departure day instead? Show `walk-back`.

## Traps

- **Adding the two cheapest costs.** The order of the days is ignored. Ask: "Which day is the cheapest return on, and can any departure come before it?" Let them run `cheapest-return-first`.
- **Fixing the cheapest departure first.** The search for a return starts only after it. Ask: "Could a dearer departure on an earlier day reach a much cheaper return?" Let them run `dearer-departure-wins`.
- **Comparing before adding.** Today's departure can then meet today's return. Ask: "On a given day, which departures may go with that day's return?" Let them run `same-day-cheapest`.
- **Starting the cheapest departure at 0.** Every trip then looks cheaper than it is. Ask: "Is there a departure that costs nothing?" Let them run `no-free-start`.

## Prerequisites

- Walking a list once with an index.
- Keeping the smallest value seen so far.
- Handling an empty list and a single day before the loop.
