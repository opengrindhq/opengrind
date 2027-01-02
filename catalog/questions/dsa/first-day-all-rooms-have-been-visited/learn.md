## Pattern

Dynamic programming on first arrival days, where the length of any earlier trip is the difference of two of them (a prefix sum).

## Key insight

When you first reach a room, every room below it has an even count, which acts like never visited. So going back repeats an earlier trip exactly, and its length is already known.

## Questions that lead there

1. Show `question`. You are in room 2 for the first time. Where are you tomorrow?
2. How would you find the answer with no cleverness at all? Show `each-day`, then step through it.
3. Why is the last room always the last one to be reached?
4. At the end of `each-day`, which days visit the same rooms as days 2 to 6? Why did that trip come out the same?
5. On the first visit to room `i`, are the counts of the lower rooms odd or even? Why must they be?
6. What does that say about the trip after you are sent back?
7. If you know the first day in every room so far, how long is the trip from room `back` to room `i`?
8. Besides that trip, which two more days does it take to get past room `i`?
9. Show `room-by-room`, then step through it. Ask for the sum before each step.
10. What happens when a room sends you back to itself?

## Traps

- **Counting only the room you go back to.** Ask: "On the way up again, which other rooms do you pass through?" Let them run `all-zeros-four`.
- **Leaving out the modulo.** The days can double with every room. Let them run `back-to-zero`.
- **A negative difference after the modulo.** Ask: "Can a later first day hold a smaller number than an earlier one?" In C++, Java and JavaScript, add the modulus before the remainder. Let them run `wrapped-difference`.
- **Forgetting the day back or the day on.** Ask them to count the days in `example-1` by hand: room 0 twice, then room 1.
- **Going one room too far.** The answer is the first day in the last room, not the day after getting past it. Let them run `example-1`.
- **Walking every day.** It is correct but far too slow. Let them run `back-to-zero`.

## Prerequisites

- Arrays and a single pass over them.
- Odd and even counts, and the modulo operation.
- Building an answer from earlier answers in a list.
