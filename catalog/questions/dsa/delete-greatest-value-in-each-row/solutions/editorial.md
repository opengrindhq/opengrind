## Play every round

Every row loses one value in every round, and the largest one can be anywhere in its row. The simplest way is to do exactly what the task says.

In each round, look through every row for its largest value and take it out. Keep the largest value taken, and add it to the total. The code marks a value as taken by setting it to 0, which is smaller than any real value.

The picture below plays the fourth example. Watch the second grid. Each round adds one column to it, and the tinted value in that column is the score.

<figure data-figure="rounds"></figure>

This is correct because it is the task itself. Its cost comes from the searching. Each of the `n` rounds looks through all `m × n` cells again, so the time is O(m n²). The copy of the grid takes O(m n) space.

A 50 by 50 grid needs only 125,000 looks, so this passes. But most of that work is repeated: round 2 searches the same values round 1 just searched.

## Sort each row, then add up the column maxima

Read across a row of the second grid above. The first row gave up 9, then 6, then 4, then 1. Each row always hands over its values from largest to smallest, whatever the other rows do.

So we can know the whole order before round 1. Sort each row from smallest to largest, and the last column holds everything round 1 takes. The column before it is round 2, and so on. The score of a round is the largest value in its column, called the column maximum.

The picture below shows the grid with its rows in order, then reads one column at a time from the right.

<figure data-figure="columns"></figure>

The scores are 9, 7, 5 and 3, the same as before, and they add up to 24.

### Why it's correct

Moving values around inside a row changes nothing, because a round takes the row's largest value wherever it sits. Once the rows are sorted, the largest value left in each row is always in the last unused column. So each round takes exactly one column, and every column is used once. Equal values in a row are no problem: they sit side by side and go one per round.

The sorting can't be skipped. In `grid = [[2, 7], [9, 1]]`, the column maxima of the unsorted grid are 9 and 7, which add up to 16. But 9 and 7 both leave in round 1, and only 9 scores. The answer is 11.

The other common slip is to add each row's largest value once. That scores the rows instead of the rounds, and it ignores every round after the first.

### Cost

Sorting one row of `n` values takes O(n log n), and there are `m` rows, so the sorting takes O(m n log n). Reading the columns visits each cell once, which is less. The code sorts a copy so the caller's grid stays as it was, and that takes O(m n) space.
