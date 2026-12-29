## Pattern

A cost for every sliding block, kept up to date with two heaps, then dynamic programming to choose blocks that share no position.

## Key insight

The cheapest level for a block is its median. Cut the block there: a count and a sum for each half give the whole cost, and one slide changes only a few numbers.

## Questions that lead there

1. Show `question`. Can one move ever help two of the chosen blocks? So what can we work out first, on its own?
2. Take the numbers 1, 6 and 3. To what value would you bring them all? What does it cost? Try the values next to it.
3. Why is the middle number never beaten? Show `level-each-block`, then step through it.
4. Would the average do as well? Show `average-trap`, and stop at the last block. Which number pulled the level away?
5. Every block now has a cost. Can we simply take the cheapest one first? Try it on this list.
6. Look at the last number. What are the only two things that can happen to it?
7. If a block ends there, how many numbers are left for the other blocks? Show `choose-blocks`, then step through it.
8. How much work is it to sort every block when a block holds 50,000 numbers? How much really changes from one block to the next?
9. Cut the sorted block at its middle. Which number do you need from the smaller half? What gives it to you quickly?
10. Can you get the total distance from a count and a sum for each half?
11. A number leaves the block, but it is deep in its half. What must change now, and what can wait? Show `two-halves`, then step through it, and watch the 6.

## Traps

- **Levelling at the average.** Ask: "For 1000000, 1 and 1, how many numbers have to move?" Let them run `one-spike`.
- **Taking the cheapest block first.** Ask: "After you take the block at position 2, where does the second one go?" Let them run `cheapest-in-the-middle`.
- **Letting two blocks share a position.** The other blocks must end before this one starts. Looking back one place too few gives 7 on `cheapest-in-the-middle`, not 9.
- **Reading a number that has left.** A top must be checked before it is used. Without the check, `repeated-pairs` gives 14 instead of 0.
- **Adding in 32 bits.** In C++ and Java the total can pass 7 billion. Let them run `big-windows`.

## Prerequisites

- Sorting, and the median of a list.
- Heaps: adding, reading the top, and removing it.
- Sliding a fixed-size block along a list.
- Dynamic programming on the first so many items of a list.
