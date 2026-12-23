## Pattern

Two hash maps: one holds what is unfinished, by rider, and one holds a summary of what is finished, by pair of stations.

## Key insight

An average is a sum divided by a count. So a finished trip can be added to two numbers for its ordered pair of stations and then forgotten. A question is one lookup and one division.

## Questions that lead there

1. Show `question`. Rider 7 taps out at Mill at time 9. How long was the trip, and how do you know?
2. So what must the system remember about a rider between the two taps, and until when?
3. The trip is finished. What is the simplest thing to do with it, and how would you then answer a question? Show `scan`, then step through it.
4. The last question is the same as the first. What did the system do again? What does that cost with 5,000 trips and 10,000 questions?
5. What do you need to know to work out an average?
6. A new trip of 9 ends after a trip of 7. How do those numbers change? Do you still need the 7 on its own?
7. Show `totals`, then step through it. Why can each trip be crossed out?
8. When rider 7 goes back from Mill to Harbor, which entry changes?
9. Could you keep only the average for each pair, without the count?

## Traps

- **Mixing the two directions.** Ask whether the trip back says anything about the trip there. Let them run `both-ways`.
- **Dropping the fraction.** Ask what the total divided by the count gives when it doesn't come out even. Let them run `uneven-split`.
- **Keeping the first tap-in.** Ask what the system should know about a rider who has just left. Let them run `rider-repeats`.
- **Joining the names with nothing between them.** Ask what key A to BC gets, and what key AB to C gets.

## Prerequisites

- Hash maps, with a pair of values or a joined text as the key.
- An average as a sum divided by a count.
- A class that keeps its state from one call to the next.
