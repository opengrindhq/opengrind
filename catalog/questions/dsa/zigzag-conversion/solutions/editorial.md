## Work out each character's row, then collect row by row

The answer reads the zigzag across, but the text runs along it, down and up. We need to know which row each letter lands in.

Drawing the zigzag would tell us, but we don't have to. It repeats: from the top row down to the bottom, then back up to just before the top. With 3 rows, each trip is 4 letters long. With `rows` rows, it is `2 × (rows - 1)`, called the period.

Divide a letter's position by the period and keep the remainder. That is its place in its trip. On the way down, the place is the row. On the way up, the row is the period minus the place.

The picture below works out the row of each letter in the first example. Watch D, the first letter on the way up.

<figure data-figure="row-from-position"></figure>

Now collect the answer. Scan the whole text for row 0 and keep its letters, then scan it again for row 1, and so on. In the next picture, every tinted cell is one check.

<figure data-figure="scan-rows"></figure>

Each letter is kept once but checked once per row. That is O(n × rows) time, and O(n) space for the row numbers and the answer. With 1,000 letters and 1,000 rows it is a million checks, which passes here. Still, most of them find nothing.

## Bounce between the rows as you read the text

We only scan again because a letter from row 1 can't join the answer until row 0 is complete. So give every row a list of its own. Then each letter can be stored the moment we meet it.

We don't need the period either. The next row is always one step away. It is enough to remember two things: the current row, and whether we are heading down or up.

Put the letter in the current row's list. At the top row, set the direction to down. At the bottom row, set it to up. Then move one row. After the last letter, join the lists from the top down. This way of following the moves one by one is called simulation.

The picture below runs this on the same text. Watch the direction at C and E, the two turns. The zigzag is there for you to follow; the code keeps only the lists.

<figure data-figure="bounce"></figure>

### Why it's correct

The current row always matches the zigzag, because both move one row per letter and turn at the same two rows. We take the letters from left to right, so each list ends up in the order its row is read. Joining the lists from the top is then exactly the reading the question asks for.

### The single row

One row is both the top and the bottom, so there is nowhere to move. The walk would set the direction to down and step off the only row. The first approach breaks too: its period is `2 × (1 - 1) = 0`, and we can't divide by zero. The test `s = "abcd"` with 1 row catches both. The answer is the text itself, so return it before anything else.

More rows than letters needs no special care. The walk never reaches the bottom, and the unused lists stay empty.

### Cost

Each letter is stored once and joined once, which is O(n). Making and joining the lists also takes a step per row, so the full time is O(n + rows). The lists hold every letter, so the space is O(n + rows) too.
