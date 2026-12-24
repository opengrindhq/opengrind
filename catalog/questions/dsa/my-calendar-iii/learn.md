## Pattern

A sweep line: turn each booking into a change at its start and a change at its end, then add the changes up in time order.

## Key insight

The number of bookings overhead changes only at a start or an end. Write down 1 at each start and -1 at each end, and the running total is the number of bookings at every moment. Its largest value is the answer. At a shared time the -1 goes first.

## Questions that lead there

1. Show `question`. After the third booking, where is the busiest moment, and how many bookings cover it?
2. Move along the time line from left to right. Where can the number of bars overhead go up?
3. So which moments are enough to check? Show `every-start`, then step through it.
4. In that run, why does the booking from 0 to 4 not count at 4?
5. How much work is one call when there are 400 bookings? Which bars do we count again and again?
6. Going from one time to the next, what is the least you need to know to update the count?
7. What two things would you write down for one booking, and where? Show `two-changes`, then step through it.
8. How do you get the number of bookings at any time from that list? Work it out by hand for the three bookings, then show `sweep` to check.
9. Which part is kept from one call to the next, and which part starts again?
10. Two bookings meet at 4. What if the start were added first? Show `tie`.

## Traps

- **Starts before ends at a shared time.** Bookings that only meet are counted as overlapping. Let them run `back-to-back-chain`.
- **Counting only at the new start.** The busiest moment can come later, inside the new booking. Let them run `earlier-inside`.
- **Looking only at the new booking's own stretch of time.** The answer is for the whole calendar, and an older overlap may be larger. Let them run `earlier-peak-stands`.

## Prerequisites

- Sorting a list of pairs, and how the language orders two pairs with the same first value.
- A running total.
