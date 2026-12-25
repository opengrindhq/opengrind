## Pattern

Count the copies of each value, then greedily remove the values with the most copies.

## Key insight

Choosing a value removes all its copies, and every value costs the same: one. So the biggest piles are the best buy. If the biggest few can't reach half, no other choice of that many values can.

## Questions that lead there

1. Show `question`. If you choose 4, how many entries leave the list?
2. How many entries have to go before you can stop? Is exactly half enough?
3. What if you take the values in the order they appear? Show `first-seen`, then step through it.
4. What did the first choice cost, and how many entries did it remove?
5. Which pile would you remove if you could choose only one? Show `biggest-first`, then step through it.
6. After the first pile, how do you know that one value can't be enough?
7. What does the sort cost for 100,000 entries, all different?
8. How big can a pile be? Could the size itself tell you where to put it? Show `fill-buckets`, then step through it.
9. In which direction would you read the buckets, and when do you stop? Show `read-buckets`, then step through it.

## Traps

- **Taking values in order of first appearance.** Ask: "Does the value you meet first remove the most entries?" Let them run `first-seen-trap`.
- **Insisting on more than half.** Ask: "If exactly half is left, are you done?" Let them run `pair-tie`.
- **Emptying a whole bucket at once.** Ask: "If eight values share a bucket, do you need all of them?" Let them run `all-distinct`.

## Prerequisites

- Counting how often each value appears, with a hash map.
- Sorting a list of numbers.
- Using a number as an index into a list.
