## Scan ahead from every position

One value can appear many times, and each two of its copies make a pair. We don't know which value, or which pair, is the widest.

The simplest way is to try every position as the start. From each one, look at every later position and note the last one that holds the same value. Subtract the start from it, and keep the largest distance.

The picture below walks the first example, `nums = [1, 2, 1, 3, 2, 1]`. The grid beside the list has a cell for every pair of positions: the row is the earlier one, the column the later one. Each step compares one whole row, and the farthest match in it turns green.

<figure data-figure="scan-ahead"></figure>

It is correct, because every pair is compared. But 100,000 positions make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow.

Look again at the starts at positions 0 and 2. Both hold 1, and both scans end at the same last 1. Position 2 starts later, so it could never win. We want to skip starts like that.

## Remember the first position of each value

Turn the question around. Stand at the later position of a pair and ask where the earlier one should be. It should be as far back as possible, and that is the first place the value appeared.

So one number per value is enough: its first position. Keep these in a table that finds a value's first position in one lookup. Such a table is called a hash map.

Walk the list once. For each position:

1. Look up its value in the table. If it isn't there, this is the first copy: add the value and this position.
2. Subtract the value's first position from this one. A first copy gives 0, which changes nothing.
3. Keep the distance if it is the largest so far.

The picture below runs this on the same list. Watch the grid: each step settles a whole column. At most one pair in it is measured, in green, and the rest are crossed out. Watch the table too: an entry never changes once it is written.

<figure data-figure="first-copy"></figure>

### Why nothing is missed

Every pair has a later position, so it belongs to one column. In that column, a pair of different values doesn't count. Among the pairs that do count, the one starting at the first copy is the widest. That is the pair we measure, so no wider one is skipped.

The trap is to overwrite the table on every repeat. Then each distance runs from the previous copy, not the first. On `nums = [1, 2, 1, 1]` that measures 2, then 1, and returns 2. The answer is 3, from position 0 to position 3.

### Cost

Each position needs one lookup, and at most one new entry. Both take constant time on average, so this is O(n) time. The table holds one entry for each different value. When most values differ, that is close to one per position, so it is O(n) space.
