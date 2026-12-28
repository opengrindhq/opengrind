## Pattern

Build the answer directly. Take numbers from the two ends of a range in turn, so that each gap is one smaller than the last.

## Key insight

The free numbers sit side by side, right next to the number just placed. So the gap to their far end equals how many are free. Each turn uses one up, so `k + 1` numbers give the gaps `k` down to 1. A climb through the other numbers adds only gaps of 1, a size the row already has.

## Questions that lead there

1. Show `question`. How many different gap sizes does this row have, and which are they?
2. What gap sizes does the plain row 1, 2, 3, 4, 5 have? For which `k` is it already the answer?
3. With the numbers 1 to 4, what is the largest gap you can make? Which two numbers make it?
4. Show `shrink` at its start. We need three sizes from four numbers. After placing 1, which number gives the largest gap?
5. Step through `shrink`. How many numbers are free before each turn, and how large is the gap? Why are the two always equal?
6. So how many numbers do you need to make the gaps `k` down to 1?
7. Now there are seven numbers and `k` is 4. How many are left over? Where can they go without adding a size?
8. Show `climb-first`, then step through it. What is the gap where the climb meets the last part?
9. How would the row change if the last part started with its highest number?
10. What should the row be when `k` is 1? Does your code give that?

## Traps

- **Giving the last part only k numbers.** Ask: "How many gaps are there between k numbers?" Let them run `two-sizes-four`, then show the one-short picture and step through it.
- **Starting the last part with its highest number.** Ask for the gap where the climb meets it. Let them run `example-1`: the row gets three sizes, not two.
- **Taking turns over all the numbers.** That makes every size from 1 to n - 1. Ask what happens when k is smaller. Let them run `example-1`: the row gets four sizes.

## Prerequisites

- Building a list one item at a time.
- Absolute difference of two numbers.
- Moving two positions toward each other.
