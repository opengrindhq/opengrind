## Add up every earlier column

Any word can supply any letter, so there are far too many ways to list. With 1,000 words, even one letter can have 1,000 ways.

But it doesn't matter which words hold a letter. It only matters how many do. If 2 words hold `c` in a column, every way that takes a `c` there comes in 2 versions. So first count, for each column, how many words hold each letter.

Now spell the target letter by letter. For each column, count the ways whose latest letter comes from that column. The letter before it must come from an earlier column. So add up the ways that end in every earlier column, then multiply by the number of words that hold the new letter here.

The picture below spells `bcd` from three words, the fourth example. Each row is one more letter of the target. Watch the blue cells: these are the ones added up for the purple cell.

<figure data-figure="add-again"></figure>

Every way has one last column, so it is counted in exactly one cell of its row. The answer is the sum of the last row.

But the blue cells are added again for every column. For a target of `m` letters and words of `L` letters, that is O(m · L²) time. Counting the letters of `n` words adds O(n · L). At the largest size the sums alone take about 500 million additions. The space is O(L), for one row and the letter counts.

## Walk the columns once

Each sum is the one before it plus one more cell. So keep the running sum instead of adding it again.

Read the columns from left to right. For each prefix of the target (a beginning of it), keep the number of ways to spell it from the columns read so far. Call it `ways[i]` for the first `i` letters. The empty prefix has 1 way, which is to take nothing.

A new column leaves every old way in place. It can also supply the last letter of a prefix. That adds `ways[i - 1]`, the count for the prefix one letter shorter, times the number of words that hold the letter here.

In the picture below, each step reads one column. The blue counts are the ones read, and the purple counts are the new ones.

<figure data-figure="running-counts"></figure>

The last row is 4, 8 and 9. Those are the sums of the three rows in the first picture, found without adding anything twice.

### Why the longest prefix goes first

The code keeps one row and changes it in place, so the order matters. The count for `bc` must read the count for `b` from before this column. Going from the longest prefix down does that.

The next picture goes from the shortest up. Now `bc` reads a count that has just changed.

<figure data-figure="shortest-first"></figure>

It returns 29, and the answer is 9. The extra ways take two letters from one column. Different words can hold `b` and `c` in the same column, so the target needs no repeated letter for this to go wrong. The smallest test that catches it is `single-column-repeat`: one column can't give both letters of `aa`, so the answer is 0.

### Keeping the numbers small

The true count can have thousands of digits. We only add and multiply, so taking the remainder modulo 10^9 + 7 after every update gives the same final answer. Test `mod-overflow` fails without it.

### Cost

Counting the letters reads each of the `n · L` letters once. Each of the `L` columns then updates `m` counts. That is O(n · L + m · L) time, about 2 million small steps at the largest size. The row has `m + 1` counts, and the 26 letter counts never grow, so the space is O(m).

This is dynamic programming: each count is built from smaller counts that are already known.
