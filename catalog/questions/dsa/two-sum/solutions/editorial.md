## Check every pair

Two numbers in the list add up to the target, but we don't know where either one sits.

The simplest way is to try every pair. Add the two values and compare the sum with the target. The first pair that matches is the answer.

The picture below walks the first example, `nums = [5, -2, 8, 1]` with target 9. The grid beside the list has a cell for every pair: the row is the earlier number, the column the later one. Each step adds one pair. A miss is crossed out, and the pair that matches turns green.

<figure data-figure="every-pair"></figure>

It is correct, because every pair gets checked until one matches. But each sum settles only one cell. With 10,000 numbers there are about 50 million cells, so this is O(n²) time and O(1) space. We need a way to settle many pairs at once.

## One pass with a lookup table

Take one number, say 8. With target 9, only a 1 can finish its pair. Every number has exactly one value it needs: the target minus itself.

So there is no need to add 8 to each number before it. Ask one question: did a 1 come by earlier? A table that maps each number already passed to its position answers that in one lookup.

Walk the list once. For each number:

1. Work out the value it needs.
2. Look that value up in the table. If it is there, return its position and this one.
3. If not, add this number and its position to the table, and move on.

The picture below runs this on the same list. Watch the grid: a lookup that finds nothing crosses out a whole column, every pair of this number with an earlier one. Then watch the last step. When 8 asked for 1, the 1 hadn't come yet. When 1 arrives, it asks for 8, and 8 is waiting in the table.

<figure data-figure="lookup"></figure>

A table that finds a value by its key like this is called a hash map.

### Why nothing is missed

Every pair has an earlier number and a later one. By the time the later one asks, the earlier one is already in the table. So each pair is settled exactly once, in the later number's column.

The order matters: look up first, then add. If a number were in the table before it asked, it could find itself. On `nums = [5, 1, 9]` with target 10, the 5 needs a 5. A table filled in advance returns position 0 twice, but the answer is the 1 and the 9.

### Cost

Each number is looked up once and added at most once. A lookup takes constant time on average, so this is O(n) time. The table can hold almost every number, so it is O(n) space.
