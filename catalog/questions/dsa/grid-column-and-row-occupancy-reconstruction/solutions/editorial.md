## Look ahead before each choice

A column with one house can put it in either row. Choose the wrong row, and a later column may have no room.

We could try both rows for every such column. But each one doubles the number of grids, so 30 of them already give about a billion. We want to choose once and never go back.

### Favouring the top row goes wrong

The simplest rule is to go left to right and fill the top row while it still needs houses. The picture below runs it on the fourth example. Watch the top row's need as the last column comes up.

<figure data-figure="top-too-soon"></figure>

The last column holds two houses, so one of them must go on top. But the top row was already full. Column 2 took a place there, and it could have used the bottom row instead.

### Keep places for the columns that need them

Every column with two houses takes one place in the top row. So before we put a single house on top, count the columns with two houses still to come. If the top row needs more houses than that, it can spare a place. Otherwise, the house goes to the bottom row.

Watch the orange cells in the picture below. They are the later counts read before each choice.

<figure data-figure="look-ahead"></figure>

This never blocks a column with two houses in the top row. If a grid exists, the bottom row has room too. At the end both needs must be exactly 0. If either isn't, no grid fits, and we return an empty list.

### Cost

Each single column reads every column after it. With 100,000 single columns, that is about 5 billion reads. So it takes O(n²) time for `n` columns. The two rows we return take O(n) space.

## Force the two-house columns, then split the singles

The orange rows above read the same late columns again and again, always to find the ones with two houses. Those columns never had a choice. So settle them first, and there is nothing left to look ahead for.

### First pass: what has no choice

- A count of 2 means both cells are 1.
- A count of 0 means both cells are 0.
- A count of 1 leaves a choice, so the column waits.

Each time we fill a column with two houses, both rows need one fewer. The picture below makes this pass.

<figure data-figure="forced-first"></figure>

### Second pass: split the rest

The waiting columns are all alike: each brings one house to one row. So it doesn't matter which ones go on top, only how many. The top row takes as many as it still needs, and the bottom row takes the rest.

<figure data-figure="split-singles"></figure>

The answer is `[[1, 0, 0, 1, 0, 1], [0, 0, 1, 1, 1, 1]]`. Taking a safe choice each time and never undoing it is called a greedy algorithm.

### Check before you split

Between the passes, two things must hold:

- The two needs add up to the number of waiting columns. In the second example three columns wait, but the rows need only two houses.
- Neither need is below 0. The first check can't see this.

Take `column_counts = [2, 0, 1]` with `top = 0` and `bottom = 3`. Both sides hold 3 houses in total. But column 0 needs a house on top, where none is allowed. The needs become −1 and 2. They add up to 1, which is the number of waiting columns, and still no grid fits.

### Why it is correct

Every valid grid fills the columns with two houses the same way, so the first pass can't be wrong. After it, each waiting column supplies one house. If both checks pass, the top row gets exactly what it needs, and what is left is exactly what the bottom row needs. If either check fails, no split can work.

### Cost

The first pass reads each column once, and the second reads each waiting column once. That is O(n) time. The two rows and the list of waiting columns take O(n) space.
