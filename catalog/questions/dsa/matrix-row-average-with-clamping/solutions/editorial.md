## Score every row, then pick

Nothing here is hard to compute, but the rules are easy to get slightly wrong. A bad reading still takes up a round. The average is rounded before rows are compared. Several rows can share the top score.

So first turn every row into one number, its score. Replace each reading outside 1 to 100 with 0, add the three values and divide by 3.

Rounding depends on what is left over. With 0 left over, the average is already an integer. With 1 left over, the fraction is a third, so round down. With 2 left over, it is two thirds, so round up.

The picture below scores the five rows of the fourth example. Watch row 1, where two readings are crossed out, and row 4, where the score is rounded up.

<figure data-figure="score-rows"></figure>

Now the highest score is easy to find. If it is below 70, return an empty list. Otherwise go over the scores again and collect each row that has it, as the next picture shows.

<figure data-figure="pick-rows"></figure>

Both passes look at each row once, so this is O(n) time. It also stores a score for every row, which is O(n) space, even when one row wins.

## Clamp, average, and track the best rows in one pass

Most of those stored scores are no use. Once a row has scored 95, a row that scored 75 can never be in the answer.

So go through the rows once, and keep only the best score so far and the list of rows that have it. Each new score does one of three things:

- **Higher than the best:** every row in the list is beaten. Start a new list with this row.
- **Equal to the best:** add this row to the list.
- **Lower than the best:** change nothing.

The rounding gets shorter too: add 1 to the total, divide by 3 and drop the fraction. The 1 reaches the next multiple of 3 only when 2 were left over, which is exactly when we round up. Setting out-of-range readings to 0 first is called clamping here. It also means the total is never negative, so dropping the fraction is safe in every language.

The picture below runs this on the same five rows. Watch the list under the chart: it grows at row 2, then starts again at row 3.

<figure data-figure="one-pass"></figure>

### Why it's correct

After each row, the list holds exactly the rows seen so far that have the best score. A beaten row is safe to forget, because the best score never goes down. Rows are added in order, so the indices are already ascending. The check against 70 comes last, when the best score is final.

The trap is comparing before rounding. In the example, row 3 totals 285 and row 4 totals 284, but both score 95. Comparing totals returns `[3]`, and the answer is `[3, 4]`. Dropping the fraction fails too: `[70, 70, 69]` averages 69.67, which scores 70 and passes.

### Cost

Each row takes three readings and one comparison, so this is O(n) time. The list of tied rows is the only thing that grows. It can hold every row when all of them tie, so the space is O(n) at worst. When few rows tie, it stays small.
