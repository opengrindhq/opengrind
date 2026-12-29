## Pattern

Try every target value, with the cost of each one built up from counts. One walk down the targets keeps a running total.

## Key insight

One change can make any gap from 0 up to the pair's reach, the larger of its high value and `k` minus its low value. So each pair needs only two marks: one at its reach and one at its own gap.

## Questions that lead there

1. Show `question`. If I tell you the target gap, what do you have to work out for each pair?
2. Take one pair and one change. Which value do you keep, and where can the other one go? Show `one-change`, then step through it.
3. So what does a pair cost at its own gap, within its reach, and beyond its reach?
4. How would you find the best target with no cleverness? Show `every-gap`, then step through it.
5. Two gaps are equally common in this example. Why does one cost more than the other?
6. How many checks is that for 100,000 numbers and `k` at 100,000?
7. Read one row of the grid from left to right. How few numbers describe it?
8. Where would you note those numbers? Show `count-ends`, then step through it.
9. Walk the targets from `k` down to 0. When you move one gap lower, which pairs join, and does any pair leave?
10. How do you get the cost from the running total? Show `sweep`, then step through it.

## Traps

- **Thinking one change always makes the target gap.** Ask: "The two values are 2 and 2, and the limit is 4. Can one change make a gap of 3?" Let them run `one-loose-pair`.
- **Looking only at dropping a value to 0.** Raising the other value to the limit may make a wider gap. Let them run `example-2`, where a pair of zeros must become a gap of 6.
- **Charging one change to a pair that already has the target gap.** Let them run `example-1`.
- **Using only the count at the target, not the running total.** Pairs that reach further can also make this gap. Let them run `example-3`.

## Prerequisites

- Counting how often each value appears, in an array indexed by value.
- Keeping a running total along an array.
