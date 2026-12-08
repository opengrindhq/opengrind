## Pattern

A game that keeps removing one item from a circle, where the next start depends on the last removal. Look for a way to carry the answer from a smaller circle to a bigger one.

## Key insight

The game after the first removal is the same game on a circle one friend smaller, starting from a known place. So the winner's seat in the small circle moves forward by k, wrapping around the bigger circle, to give the seat in the big one.

## Questions that lead there

1. Play 4 friends counting 3 by hand. Who leaves first? Where does the next round start?
2. After that first removal, what does the rest of the game look like?
3. If the circle had one friend, where would the winner sit?
4. Going from a circle of size 3 to size 4, how far does the winner's seat move?
5. What does the seat look like when it passes the end of a circle, and how does modulo help?
6. After you've built the seat up to size n, what do you still need to do to get a friend's number?

## Traps

- **Counting empty seats.** Ask: "When the count passes a friend who already left, does that friend count?" Let them run `six-count-four`.
- **The same trap with a longer count.** Let them run `ten-count-four` and `twelve-count-five`.
- **Rotating k places instead of k - 1.** The start friend is already the first one counted. Let them run `nine-friends-count-one`.
- **Forgetting the final plus one.** Seats start at 0 but friends start at 1. Let them run `two-friends-count-one`.

## Prerequisites

- Lists, queues, and modulo arithmetic.
- Simulating a process step by step before looking for a shortcut.
