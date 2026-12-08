## Try every guess, with no memory

Take a range of numbers `lo` to `hi`. Try each guess `x` in it. A wrong guess costs `x`, and then the number is on one side, either `lo` to `x - 1` or `x + 1` to `hi`. We have to plan for the worse side. So the cost of guessing `x` is `x` plus the larger of the two side costs. The best first guess is the one with the least such cost.

Each side is a smaller version of the same game, so this recursion is correct. But it solves the same smaller ranges over and over. The number of calls grows exponentially with `n`, and it is far too slow even for n around 20.

## Fill a table over ranges, short to long

Store the answer for each range, `best[lo][hi]`, in a table. A range of one number costs nothing. For a range of two or more numbers, try each guess `x`:

`cost(x) = x + max(best[lo][x - 1], best[x + 1][hi])`

An empty side costs nothing. Fill the table by range length, so both sides are ready before they are used.

Take `n = 5`. The first guess options for the whole range are:

| First guess | Pay if wrong | Worse side | Total |
|---|---|---|---|
| 1 | 1 | 2 to 5 costs 6 | 7 |
| 2 | 2 | 3 to 5 costs 4 | 6 |
| 3 | 3 | 1 to 2 costs 1, and 4 to 5 costs 4, so 4 | 7 |
| 4 | 4 | 1 to 3 costs 2 | 6 |
| 5 | 5 | 1 to 4 costs 4 | 9 |

The cheapest first guess costs 6, so `n = 5` gives 6.

The table has about n² entries, and each one tries about n guesses, so the time is O(n³). At n = 200 that is roughly a million steps, which runs well within the limit.
