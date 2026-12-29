## Pattern

Sort the choices by price, take the dearest one left each time, and count what each one costs now.

## Key insight

Each line is paid once, and once more at every line it meets that was cut before it. So at each crossing one of the two lines pays again. Cutting the dearer one first leaves the cheaper price to pay, at every crossing.

## Questions that lead there

1. Show `question`. Cut any one line across the whole cake first. How many times is it paid?
2. Now cut a line the other way. How many cuts does it need this time, and why?
3. What is the simplest order you could use? Show `rows-first`, then step through it.
4. In the last step, two cells are red. Which line could have paid there instead?
5. Look at just two lines that cross. Show `one-crossing` up to the first cake. Who pays twice?
6. What changes if the other line goes first? Now show the second cake.
7. Do two lines that run the same way ever change each other's cost?
8. So which line should go first of all, and which one next? Show `dearest-first`, then step through it.
9. Compare its grid with the one from `rows-first`. Could any order put a smaller number in a cell?
10. How do you find the number of pieces a line crosses without drawing any crossings?

## Traps

- **Cutting one direction first, whatever the prices.** Ask which line pays where the dear vertical line meets the cheap horizontal one. Let them run `rows-first-trap`: they get 23, and the answer is 20.
- **Taking the cheapest line first.** It sounds thrifty, but it leaves the dear lines for the most pieces. Let them run `tail-trap`: they get 60, and the answer is 30.
- **Multiplying by the wrong count.** A horizontal line is cut once in each vertical strip, not in each horizontal one. Let them run `example-1`: they get 31, and the answer is 37.
- **Stopping when one list runs out.** The other list still holds lines to cut. Let them run `tail-trap`: they stop after the one vertical line, at 10.
- **Keeping the total in 32 bits.** In C++ or Java it overflows. Let them run `max-size-equal-prices`, where the total is close to 10^13.

## Prerequisites

- Sorting a list from largest to smallest.
- Walking two sorted lists together with one position in each.
- Saying why a greedy step is safe, at least informally.
