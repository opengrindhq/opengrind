## Pattern

A fixed-size sliding window over the ones, priced around its median with prefix sums.

## Key insight

Count the zeros before each one. A swap changes one count by 1, and ones that stand side by side have equal counts. So each group meets at its middle count, and two sums give the price.

## Questions that lead there

1. Show `question`. Which five ones would you gather, and where?
2. Pick one of the ones and count the zeros before it. What does one swap with a zero do to that count? Show `two-swaps`, one stage at a time.
3. What is true of the counts once the ones stand side by side?
4. A one is at position 7, with four ones before it. How many zeros are before it?
5. Would you ever leave out a one in the middle of your group and take one further away?
6. Five counts must become equal. Which shared value costs the least? What happens if you raise it by 1?
7. Show `every-group`, then step through it. Work out the gaps before each step.
8. Two neighbouring groups share four of their five ones. What are we adding up again?
9. Can a one before the middle have a higher count than the middle one? So what do you need to know about that side?
10. Show `two-totals`, then step through it. Which two totals give the sum of the blue columns?
11. What changes when `k` is even?

## Traps

- **Using raw positions.** Ask: "Does this one have to land on its neighbour, or beside it?" Let them run `gap-trap`: the positions say 2, one swap is enough.
- **Meeting at the first one.** Ask who moves and who stays. Let them run `long-gaps`: meeting at the first one costs 25, the middle one 17.
- **Meeting at the average.** Ask what one far count does to it. Let them run `dense-edges`: the average, rounded down, costs 5, the middle count 4.
- **Treating both sides as the same size.** With an even k they aren't. Let them run `two-pairs`: pricing with half of k ones on each side gives 2, not 5.
- **Pricing only the first group.** Let them run `example-4`: the first group costs 4, the second 2.

## Prerequisites

- Prefix sums.
- A window of fixed size moving along a list.
- Why the median makes the total distance smallest.
