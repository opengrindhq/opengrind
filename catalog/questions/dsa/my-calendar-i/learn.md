## Pattern

Keep intervals that never overlap in order of start, and check each new one against the two beside its place. Finding that place is a binary search, or a lookup in an ordered map.

## Key insight

Bookings never overlap, so in order of start they are in order of end too. If the booking just before the new event's place has ended, all the earlier ones have. If the booking just after starts late enough, all the later ones do.

## Questions that lead there

1. Show `question`. Which of the three events can be booked? Why is the third one fine when the first ends at the same moment?
2. Write the exact test for when two events share a moment. Should the signs be strict?
3. How would you write `book` with no cleverness at all? Show `every-booking`, then step through it.
4. Look at the last step. Did we need that comparison, once the event was seen to start as 50 to 60 ends?
5. Suppose the bookings are in order of start. What do you know about their ends, and why?
6. The booking just before the new event has ended in time. What about the ones further back?
7. And the one just after? What does it say about every booking further on?
8. Show `two-neighbours`, then step through it. At each call, ask which bookings are grey and why they are safe to skip.
9. A long event covers three bookings. Which comparison catches it?
10. How do you find the new event's place quickly? What does it cost, and what does adding the event cost?

## Traps

- **Checking only the new start.** Ask: "The start is free. What if the event runs into the next booking?" Let them run `trap-swallows`.
- **Counting events that only touch as a clash.** Ask whether an event that starts at 20 shares a moment with one that ends at 20. Let them run `touching-end`.
- **Looking only at the booking before.** Ask what stops the new event from running too long. Let them run `gap-too-small`.
- **Looking only at the booking after.** Ask what happens when a long booking is already running. Let them run `inside-existing`.
- **Losing a booking with the same start.** Ask: "Is that booking before the place, or after it?" If the code says neither, let them run `same-start`.

## Prerequisites

- Comparing two time intervals.
- Binary search on a sorted list, or your language's ordered map: `map` in C++, `TreeMap` in Java.
- A class that keeps its data between calls.
