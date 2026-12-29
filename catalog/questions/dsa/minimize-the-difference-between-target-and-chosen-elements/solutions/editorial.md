## Try every choice

Each row on its own is easy. But the best number in one row depends on what the other rows give, so you can't settle a row by itself.

The simplest way is to try every choice. Take a number from the first row, then one from the second, and carry the total along. After the last row, measure how far the total is from the target.

The picture below does this for the first example. Watch the totals at the bottom of the tree.

<figure data-figure="every-choice"></figure>

With `m` rows of `n` numbers there are nᵐ choices, so this takes O(nᵐ) time. The calls go `m` deep, so it needs O(m) space. A grid of 70 rows has far too many choices to try.

## Track reachable totals row by row

Two choices in that tree made the same total, 5. If there were a third row, both would meet the same numbers with the same total. Whatever one could end with, so could the other.

So we only need to remember which totals can be made, not how. There are few of them: 70 rows of at most 70 can't go past 4,900.

Keep one line of marks, where column `t` is marked if some choice makes the total `t`. Before any row, only 0 is marked. Then each number in a row moves every mark to the right by that number. All the moved marks together make the next line.

The picture below runs this on `[[1, 4], [4, 1], [1, 4]]`. Watch for the green marks, where two choices meet on one total.

<figure data-figure="totals"></figure>

### Read the answer

The last line holds every total that takes one number from each row. Go through its marks and keep the smallest gap to the target, which is 8 here.

<figure data-figure="closest"></figure>

This is dynamic programming: each line is worked out from the one before it.

### Why it's correct

Every choice for the rows so far is a choice for the earlier rows plus one number from this row. We add every number of the row to every earlier total. So no total is missed, and none is made up.

Two shortcuts break it:

- **Dropping totals above the target.** On `mat = [[1, 9]]` with target 8, that throws the 9 away and returns 7. The answer is 1.
- **Adding marks to the same line.** Each row needs a new, empty line. Otherwise the old marks stay, as if a row could be skipped, and a new mark can be moved again by the same row. On `[[5], [5], [5]]` with target 10, that returns 0. The only total is 15, so the answer is 5.

### Move a whole line at once

A line of marks is a row of bits. In Python, one big integer holds it, and `reachable << value` moves every mark at once. In C++, a `bitset` does the same. Joining two lines is a bitwise OR. The Java and JavaScript versions keep a plain array and move the marks one by one.

A number that appears twice in a row moves the line to the same place twice. Python skips the repeat by making a `set` of the row.

### Cost

Let S be the largest total, at most 4,900. Each of the `m × n` numbers moves a line of up to S marks, so the time is O(m · n · S). That is about 24 million single marks. Bits move in blocks of about 30 or 64, so the shifts need far fewer steps. We keep only a few lines at a time, which is O(S) space.
