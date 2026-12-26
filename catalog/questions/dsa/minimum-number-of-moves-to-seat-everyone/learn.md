## Pattern

Sort two lists and match them in order, a greedy choice backed by an exchange argument.

## Key insight

Two students whose walks cross can trade seats where they meet, and the total never goes up. So no walks need to cross: the lowest student takes the lowest seat, and so on up the line.

## Questions that lead there

1. Show `question`. What do you choose here, and what does each choice cost?
2. What if every student just goes to the nearest seat? Show `nearest`, then step through it.
3. Two students want the seat at 7. Which one should walk further, and how could you tell?
4. Show `trade` at its first stage. One student starts below the other and ends above. What must happen on the way?
5. If they trade seats at that spot, what happens to the total? Show the second stage.
6. Now each knows the new seat from the start. Can walking straight there take longer? Show the last stage.
7. So take a seating where no walks cross. Who sits in the lowest seat?
8. How do you find every pair quickly? Show `in-order`, then step through it.
9. The student at 3 leaves a seat they were standing at. Why does that cost nothing overall?

## Traps

- **Nearest seat for everyone.** Ask: "Can two students end up in the same seat?" Let them run `nearest-seat-trap`.
- **Trusting the input order.** Ask: "Why should the first student go with the first seat in the input?" Let them run `input-order-trap`.
- **Sorting only the seats.** Ask: "If just the seats are in order, do the students still line up with them?" Let them run `one-list-sorted`.
- **Dropping repeated spots,** for example by putting the seats in a set. Ask: "How many seats are there when three share one spot?" Let them run `shared-seat-spot`.

## Prerequisites

- Sorting a list of numbers.
- The distance between two numbers as an absolute difference.
