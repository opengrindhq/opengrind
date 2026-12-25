## Pattern

A difference array: record where each range starts and stops, then add the changes up from left to right.

## Key insight

Between a booking's first and last flight, nothing changes from one flight to the next. So a booking needs two writes: add its seats at its first flight, and take them away just after its last. A running total then gives the seats on every flight.

## Questions that lead there

1. Show `question`. How many seats does flight 2 have in all, and which bookings did you use?
2. How would you do it with no cleverness at all? Show `fill-each-flight`, then step through it.
3. How many writes does one booking make if it covers every flight? What about 20,000 of those over 20,000 flights?
4. Every write in one booking adds the same seats. Read the row from left to right: where do those seats appear, and where are they gone?
5. So what two numbers would you write down for one booking, and in which boxes?
6. Show `two-changes`, then step through it. Before the last step, ask what box 4 will hold.
7. Why does the row of changes have one box more than there are flights?
8. Now you have only the changes. How do you get each flight's seats back? Work out flights 1 to 4 by hand, then show `add-up` to check.
9. Pick a flight after a booking ends. Why does that booking no longer count in the total?
10. What if there were no spare box, and the seats came off at the last flight instead? Show `no-spare-box`.

## Traps

- **Taking the seats off at the last flight of the booking.** Ask whether the booking still covers that flight. Let them run `end-early-trap`.
- **No box after the last flight.** Ask where a booking that ends at flight n takes its seats back. Let them run `full-range`.
- **Overwriting a box of changes.** Two bookings can start at the same flight, so a box is added to. Let them run `double-max`.

## Prerequisites

- Arrays, and ranges that include both ends.
- Adding up values while walking from left to right.
