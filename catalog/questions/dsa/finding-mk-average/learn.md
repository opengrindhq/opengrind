## Pattern

Sums of the smallest few in a moving window: a Fenwick tree (binary indexed tree) over the values, holding a count and a sum in each block.

## Key insight

The middle needs no sorted list. The window's total, minus the sum of the k smallest, minus the largest, is the middle. The largest are what the m - k smallest leave of the total. So one question is enough: what do the c smallest add up to? File the numbers by value in blocks whose lengths are powers of two. An add changes a few blocks, and a walk with halving steps finds the c smallest in a few more.

## Questions that lead there

1. Show `question`. Which number no longer counts, and which two are left out?
2. What is the plainest way to answer a query? Show `sort-each-query`, then step through it.
3. Between the two queries, how many numbers changed? How many were sorted again?
4. Does the average need the order, or only a sum? Which sum?
5. Say you can ask what the c smallest add up to. Show `two-cuts` up to the largest. How do you get the largest without looking from the top?
6. Which two values of c does a query need? Show the middle.
7. Now file the numbers by value. Show `blocks` up to the values each block holds. Block 6 holds two values and block 8 holds eight. What rule gives the length?
8. A 3 arrives. Which blocks change, and how do you step from one to the next? Show the orange ones.
9. What happens in the tree when a number leaves the window? Show `fill-blocks`, then step through it. Which number leaves?
10. How would you find the 3 smallest from the blocks? Show `find-smallest`, then step through the walk for c = 1 first.
11. A block is refused. What does that tell you about where the last number is?
12. The walk stops just before a value with several copies. How many of them do you take?
13. How many blocks can one add or one walk touch, if values go up to 100,000?

## Traps

- **Keeping old numbers.** Ask: "Which numbers still count after the fifth add?" Let them run `old-numbers-stay-in`.
- **Taking the newest number out of the tree.** The one that leaves is the front of the queue. Let them run `old-numbers-stay-in`.
- **Taking every copy of the last value.** Only the places still empty are filled. Ask: "How many of the 3s do you need?" Let them run `duplicates-split-by-trim`.
- **Starting the walk with too small a step.** Then large values are never reached. Ask: "How far can all your steps get you in total?" Let them run `largest-values`.
- **Dividing by m.** Ask how many numbers are left after both cuts. Let them run `all-equal-window`.

## Prerequisites

- A queue that keeps the last few items of a stream.
- Powers of two, and the lowest set bit of a number.
- Running totals: the sum of everything up to a point.
