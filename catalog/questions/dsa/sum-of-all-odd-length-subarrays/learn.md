## Pattern

Contribution counting: don't add up each subarray. Count, for each number, the odd-length subarrays that hold it, and add up the shares.

## Key insight

A subarray that holds position i has i + 1 possible starts and n - i possible ends. They are free choices, so they multiply. Neighbouring choices are one odd and one even, so half of the product, rounded up, has odd length.

## Questions that lead there

1. Show `question`. Which lengths count for this list of four?
2. How would you get the answer with no cleverness at all? Show `every-window`, then step through it.
3. In the grid, what do you notice about odd and even along a row? What about down a column?
4. How many times was the 8 added in that run? Did we need the other numbers to know that?
5. Show `one-number`, up to the number picked. To hold the 20, where can a subarray start, and where can it end? Then show the starts and ends.
6. So how many subarrays hold it? Now show the block.
7. How many of those have odd length? Let them count, then show the pairs. What is the cell left over?
8. When would nothing be left over? Show `walk`, then step through it and compare the 6 with the 20.
9. How do you write "half, rounded up" with integer division?

## Traps

- **Stopping at length three.** Ask: "Which odd lengths does the statement allow?" Let them run `length-five`.
- **Rounding the count down.** Ask: "How many subarrays hold the only number in a list of one?" Let them run `one-value`.
- **Counting only the subarrays that start at the number.** Ask whether a subarray can hold the number without starting there. Let them run `three-values`.
- **Testing end minus start for oddness.** Ask for the length when start and end are the same position. Let them run `one-value`.

## Prerequisites

- Plain nested loops over a list, with a start and an end.
- Multiplying two independent choices.
- Integer division, and halving a number that may be odd.
