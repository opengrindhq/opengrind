## Group the positions, then check the table

The table never says what any letter is. It only says how pairs of suffixes compare, and some of its numbers may contradict each other.

We could try every word in alphabetical order and work out each one's table. With 26 choices for each letter, that is 26ⁿ words. We need to read the letters off the table.

### What one row tells us

Look at whether a number is zero. Entry `[i][j]` is above 0 exactly when the suffixes at `i` and `j` start with the same letter. Those first letters are the word's own letters at positions `i` and `j`.

So row `i` lists every position that holds the same letter as position `i`. The positions fall into groups, one group for each letter.

Go through the positions from left to right. A position with no letter yet starts a new group. It takes the smallest letter not used so far, and every open position with a number above 0 in its row takes the same one. The picture below does this on the fourth example. Watch which rows are skipped.

<figure data-figure="hand-out"></figure>

This word is the smallest one that could fit. Each new group must differ from every earlier group, so its first position can't hold a letter already used. It takes the smallest of the rest.

There are only 26 letters. If a 27th group appears, no word fits.

### The word may still be wrong

We read only some of the rows, and we never looked at how large the numbers are. The table below links the first position to the second, and the second to the third, but not the first to the third.

<figure data-figure="contradiction"></figure>

So the word is only a candidate. If its real table equals `lcp`, it is the answer. If not, no word is. Any word that fits has the same groups, so it differs from ours only in which letter each group uses. Swapping letters that way never changes a table.

### Rebuild the table

Counting the shared letters of every pair from scratch takes up to `n` steps for each of the n² pairs. That is too slow for 1,000 letters.

Start from the end of the word instead. If the letters at `r` and `c` differ, the count is 0. If they are equal, it is 1 plus the count for the next position in both. That count is one row down and one column right, and it is already known. Reusing smaller answers like this is called dynamic programming.

<figure data-figure="rebuild"></figure>

Each row reads only the row under it, so the code keeps just that one, in `below`. It compares each finished row with the given row and stops at the first difference. The third example stops at once:

<figure data-figure="disagree"></figure>

### Cost

Handing out letters reads one row for each letter used, at most 26 rows. Rebuilding does constant work for each of the n² cells, so the whole method takes O(n²) time. That is as good as reading the table. The word and two rows take O(n) space.
