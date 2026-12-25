## Pattern

Binary search on the answer: try a value, check whether it works, and rule out every value on one side of it.

## Key insight

A faster speed never arrives later. So the speeds split once, into late and on time, and one try in the middle settles a whole side.

## Questions that lead there

1. Show `question`. At speed 3, when does the first ride end, and when does the second train leave?
2. The rides add up to 9 km and there are 3.5 hours. Is speed 3 enough? Show `one-trip`, then step through it.
3. Which rides do you round up to whole hours? Why is the last one different?
4. With no cleverness at all, how would you find the smallest speed on time? Show `try-each`, then step through it.
5. How many tries could that take, with speeds up to 10 million?
6. Raise the speed by one. Can you miss a train you caught before?
7. So what do the arrivals look like across all the speeds? Show `one-split`, one stage at a time.
8. You try one speed and it is on time. Which speeds are settled? What if it is late?
9. Name a speed that is surely on time, if any speed is. What do the rides before the last take at the longest ride's speed?
10. Which speed should you try first? Show `halve-speeds`, then step through it.
11. When `mid` is on time, why does `high` move onto `mid` and not below it?
12. The arrival has a division in it. How can you compare it with the hour using whole numbers only?

## Traps

- **Ignoring the waits.** Ask: "If a ride ends at hour 1.5, when does the next train leave?" Let them run `no-wait-trap`.
- **Rounding the last ride up.** Ask: "Is there a train to catch after the last ride?" Let them run `waits-after-last-trap`.
- **Starting high at the longest ride.** Ask how long the last ride has when little time is left for it. Let them run `last-ride-longest-speed`, where the answer is 10^7.
- **Trying speeds one by one.** Ask how many steps that is with 100,000 rides. Let them run `max-size-equal-long`.

## Prerequisites

- Integer division, and rounding up with it.
- Binary search on a sorted list.
