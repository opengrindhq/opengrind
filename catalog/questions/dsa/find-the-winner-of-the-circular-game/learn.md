## Pattern

A circle that loses one friend each round. Play it with a queue first. Then carry the winner's seat from a small circle up to a bigger one.

## Key insight

After one friend leaves, the rest play the same game on a circle one smaller, starting `k` seats further on. So the winner's seat in the bigger circle is their seat in the smaller one plus `k`, wrapped by the bigger size.

## Questions that lead there

1. Show `question`. Who leaves first, and where does the next count start?
2. If friends who left stay in the list, what does each count have to step over?
3. In a queue with the starting friend in front, what happens to a friend who is counted but stays? Show `rounds`, then step through it.
4. In the last round only two friends are left and the count is three. Who gets counted twice?
5. The queue tracks every friend. How many of them does the answer need?
6. Once one friend has left, what game are the others playing?
7. Call the friend who starts the round seat 0. Show `seats`, then step through it. How far does a friend's seat move after each round?
8. Now read the green cells upward. How do you get from one row to the row above?
9. In which circle do you know the winner's seat without playing? Show `grow`, then step through it.
10. What do you do when the move lands past the end of the row?
11. The seat in the full circle is 3. Which friend is that?

## Traps

- **Moving k friends to the back instead of k - 1.** Ask: "Is the starting friend counted?" Let them run `example-1`.
- **Counting empty seats.** Ask: "When the count passes someone who has left, does it go up?" Let them run `six-count-four`.
- **Wrapping by n instead of the current size.** Ask: "How many seats does this circle have?" Let them run `example-1`.
- **Forgetting the final plus one.** Seats start at 0 and friends at 1. Let them run `two-friends-count-one`.

## Prerequisites

- Queues: take from the front, add to the back.
- The remainder of a division (`mod`), used to wrap around.
