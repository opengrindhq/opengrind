## Pattern

A difference array: record each change where it happens, then add the changes up along the road.

## Key insight

The number of people in the car changes only where a trip starts or ends. Record those changes once, and a running total gives the people on board at every kilometre.

## Questions that lead there

1. Show `question`. Who is in the car at kilometre 2? How do you know?
2. A trip ends at kilometre 3. Are its people still in the car there?
3. How would you check the whole road with no cleverness at all? Show `count-each`, then step through it.
4. In that run, what did we learn at kilometre 2 that we didn't know at kilometre 1? How many trips did we ask to learn it?
5. At which kilometres can the number of people change?
6. What two numbers would you write down for one trip, and where? Show `record`, then step through it.
7. Two groups meet at kilometre 3, one leaving and one getting on. What single number do you write down there?
8. Now you have only the changes. How do you get the people on board at each kilometre? Work it out by hand up to kilometre 4, then show `total` to check.
9. Why does the total still count the right people after a trip has ended?
10. What if we took the people away one kilometre after their drop-off? Show `shared-stop`.

## Traps

- **Checking each trip on its own.** Each one fits, but two together don't. Let them run `overlap-pair`.
- **Adding up all the passengers.** Ask what happens to a seat after someone gets off. Let them run `sum-only-trap`.
- **Counting people where they get off.** Ask who leaves and who gets on first at a shared stop. Let them run `touching-stops`.
- **Keeping only one trip per box.** Two trips can start at the same kilometre, so a box is added to, never overwritten. Let them run `zero-start-over`.

## Prerequisites

- Arrays and a single pass over them.
- A running total.
