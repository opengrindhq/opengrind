## Check each stretch of open cells

A cell of the board is part of two lines, a row and a column. The word can lie along either, in two directions, starting almost anywhere. The hard part is the rule about its ends.

The plain way is to try every starting cell in all four directions. For each try, compare the letters, then look at the cells just before and just after. That is correct, but slow when the board is one long open row. With 200,000 cells and a word of 100,000 letters, about 100,000 starting cells each compare up to 100,000 letters.

### The ends decide the place

Call a run of cells with no blocked cell inside, and a block or the edge at both ends, a stretch. The word can never cross a block, so it always sits inside one stretch. The picture below tries it in the top row of the fourth example.

<figure data-figure="leftover"></figure>

A stretch longer than the word always leaves a cell touching it. A shorter one has no room. **So the word must fill a whole stretch exactly.** We never have to choose where in a stretch it starts.

### Finding the stretches

Walk along a line with two markers. `start` is the first cell of the current stretch, and `end` moves forward. When `end` reaches a blocked cell, the stretch is complete, and the next one starts just after the block. The picture below cuts the first example's row.

<figure data-figure="cut-line"></figure>

This run stops at the last block, because the word fits there. In a line with no block at its end, the edge closes the last stretch. So `end` can go one place past the last cell, and the code treats that place like a block.

### Reading a stretch

Once the length is right, every letter has one cell. An open cell takes any letter. A filled cell must already hold the same letter. The word may go in either direction, so read it forwards, then backwards.

<figure data-figure="both-ways"></figure>

### The whole board

Do this for every row, then for every column. The picture below runs it on the fourth example. Watch how few stretches get their letters read: most are crossed out on length alone.

<figure data-figure="every-stretch"></figure>

The last column is the only fit, and only from the bottom up. Code that skips the columns, or never reads backwards, returns `false` here.

### Why nothing is missed

Every legal placement fills one whole stretch, and we look at every stretch of every row and column. For each one of the right length, we try both directions. So a word that fits is always found.

The near-miss is to slide the word along a longer stretch and accept any match. On the test `stretch-longer-than-word`, three open cells and the word `ab`, that returns `true`. The answer is `false`, because one open cell is left beside the word.

### Cost

Each cell is in one stretch of its row and one of its column. In each, it is read at most twice, once per direction. That is O(m × n) time. The code copies one line at a time, so the extra space is O(max(m, n)).
