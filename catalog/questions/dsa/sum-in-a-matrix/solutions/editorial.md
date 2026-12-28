## Give every round its own column

A round needs the largest number left in every row, and that number can sit anywhere. We could play the game exactly as described: search each row, remove its largest number, and repeat.

That is correct but slow. A row of 500 numbers is searched again in every round it plays. If a matrix has `m` rows of up to `n` numbers, the searching costs O(m × n²) time.

### The order is already decided

Look at one row on its own. Round 1 takes its largest number. Round 2 takes the largest of what is left, which is its second largest. No other row can change that.

So a row empties from largest to smallest, and sorting it that way tells us which round takes each number. The picture below sorts one row a step. Watch the lower grid fill: each of its columns is one round.

<figure data-figure="line-up"></figure>

### Score a column at a time

Now round 1 is the first column, round 2 the second, and so on. For each column, find the biggest number and add it to the score.

The picture below plays the four rounds. Watch round 3, where the shortest row has run out. We skip that row and keep going, because the longer rows still have numbers.

<figure data-figure="rounds"></figure>

### Why it's correct

After sorting, column `j` holds exactly the numbers that round `j + 1` takes. Ties don't matter, because equal numbers can swap places without changing any column. So the biggest number in each column is what that round adds, and the rounds end with the longest row.

### Two near misses

Leaving out the sort still gives one number from each row, but not the numbers a round takes. The next picture reads the same rows as they were given. Watch 7 and 9: they should leave in the same round, where only 9 scores.

<figure data-figure="given-order"></figure>

The second mistake is harder to spot. Sort from smallest to largest, read from the front, and any matrix with rows of equal length still gives the right answer. The rounds are only played backwards. With rows of different lengths, the columns no longer match the rounds. On `[[2, 9], [4, 4, 1]]` it returns 15, but the answer is 14.

The Java code does sort from smallest to largest, since that is what `Arrays.sort` does for `int`. It then reads each row from the back, so the largest number still comes first.

### Cost

Sorting one row of up to `n` numbers takes O(n log n), so all `m` rows take O(m × n log n). Reading the columns looks at each number once, which is less. The sorted copy of the rows takes O(m × n) space. Sorting the rows in place would avoid the copy, but it changes the caller's input.
