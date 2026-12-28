## Pattern

Sort by priority, then walk the line once. The answer depends on one moment, each customer's first turn, so the rest of the process never has to run.

## Key insight

Nobody gives a unit back. A customer who gets one in the first round is served for good. A customer who gets none either wanted 0 or found the stock empty, and no later round changes that.

## Questions that lead there

1. Show `question`. Who goes first, and how do you settle the two equal bids?
2. How would you hand out the units with no cleverness at all? Show `unit-by-unit`, then step through it.
3. Does a high bid mean you get everything you asked for first? Show `all-at-once`, then step through it.
4. With a stock of a billion units and two customers who each want a billion, how many turns is that?
5. After 3 full rounds, how many units does someone who wanted 5 hold? Someone who wanted 1?
6. So how many units do 3 rounds need? If that is too many, what about 4? Show `count-the-rounds`, then step through it.
7. Two full rounds use 5 of the 6 units. Who gets the last one? Show `units-left-over`, then step through it.
8. Now read the question again. Does it ask how many units each customer got?
9. A customer holds one unit. Can any later round put them on the list? Show `settled-early`, then step through it.
10. How can a customer who wants units still end with nothing? Show `stock-runs-out`, then step through it.

## Traps

- **Serving each customer in full.** Ask what the next customer is doing while the first takes five units. Let them run `bid-order-trap`.
- **Breaking a tie by list position.** Ask which of two equal bids asked earlier. Let them run `time-breaks-tie`.
- **Forgetting customers who want 0.** Ask how many units they receive, and so whether they are on the list. Let them run `example-3`.
- **Giving a leftover unit to someone who wants no more.** Ask who is first in line after the last full round, and what they asked for. Let them run `example-4`.
- **Starting the search at one round.** Ask how many full rounds an empty stock pays for. Let them run `zero-stock`.
- **Rounding the middle down in the search.** Ask what the middle is when lo and hi are neighbours, and whether the range then shrinks. Let them run `one-customer-enough`.
- **Returning the ids in the order they were found.** Ask in what order the line runs. Let them run `decreasing-times`.

## Prerequisites

- Sorting by one value, then by a second when the first is equal.
- A single walk over a list, keeping a count.
- For the middle approach, binary search over a range of numbers.
