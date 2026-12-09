## Pattern

Pick the best pair `i < j` in one array scan, by carrying the best value seen on the left of the current index.

## Key insight

Once the return day `j` is fixed, the only departure worth taking is the cheapest one on days `0` to `j - 1`. That cheapest value can be carried in one variable as `j` moves right, as long as day `j`'s own departure is added to it only after day `j` has been priced as a return.

## Questions that lead there

1. Write the brute force over all pairs. How many pairs is that for 100,000 days?
2. Why can't you just add the cheapest departure to the cheapest return?
3. Suppose the return day is fixed. Which departure days are allowed, and which one would you choose?
4. When the return day moves one step to the right, which new departure day becomes allowed?
5. So what do you need to remember from the days already passed, and how do you update it?
6. On each day, should you price the return first or fold in that day's departure first? Why does the order matter?

## Traps

- **Adding the two cheapest costs.** The candidate takes the smallest departure plus the smallest return, ignoring order. Ask: "Which day is the cheapest return on, and can any departure come before it?" Run `cheapest-return-first`.
- **Cheapest departure first, then a return after it.** The candidate commits to the cheapest departure and searches only after it. Ask: "Could a dearer departure earlier open up a much cheaper return?" Run `dearer-departure-wins`.
- **Same-day trips.** The candidate updates the cheapest departure with today's cost before pricing today's return. Ask: "On a given day, which departure days may pair with that day's return?" Run `same-day-cheapest`.
- **Starting the cheapest departure at zero.** The candidate seeds the running value with zero, so every trip looks cheaper than it is. Ask: "Is there a departure that costs nothing?" Run `no-free-start`.

## Prerequisites

- Looping over an array once with an index.
- Keeping a running smallest value while scanning.
- Handling empty and one-element inputs before the main loop.
