## Pattern

Try every target value, with the cost of each one built up from range ends. This is a difference array over the totals, read with a running count.

## Key insight

One move can make any total from a pair's low value plus 1 up to its high value plus `limit`. So each pair needs only three notes: where that stretch starts, just past where it ends, and the total it makes now.

## Questions that lead there

1. Show `question`. If I tell you the total, do the pairs still depend on each other?
2. Take one pair and one move. Which value do you keep, and what can the other one become? Show `one-move`, then step through it.
3. Why is there never a gap between the totals of the two choices?
4. So what does a pair cost at its own total, inside its stretch, and outside it?
5. How would you find the best total with no cleverness? Show `every-total`, then step through it.
6. Two pairs already make 9 in this example. Why does 9 cost more than 5?
7. How many checks is that for 100,000 values and `limit` at 100,000?
8. Read one row of the grid from left to right. In how few places does the cost change?
9. Where would you note those places? Show `mark-ends`, then step through it.
10. Walk the totals from left to right. How do you know how many stretches you are inside?
11. How do you get the cost from that count? Show `sweep`, then step through it.

## Traps

- **Charging one move to a pair that already makes the total.** Ask: "The pair is 1 and 1, and the total is 2. How many moves?" Let them run `two-ones`.
- **Aiming for the most common total.** Ask what the other pairs cost at that total. Let them run `example-4`.
- **Thinking one move always makes the total.** Ask: "The pair is 1 and 1, and the limit is 10. Can one move make 20?" Let them run `spread-four`.
- **Taking a pair away at the last total of its stretch, not just past it.** Let them run `constant-seven`.
- **Keeping only the low value.** Keeping the high one reaches further. Let them run `six-typical`.

## Prerequisites

- Counting how often each value appears, in an array indexed by value.
- Keeping a running total along an array.
