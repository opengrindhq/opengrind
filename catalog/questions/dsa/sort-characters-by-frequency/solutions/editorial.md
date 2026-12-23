## Recount the rest of the string for every block

The copies of a character can be scattered all over the string. We can't tell which block is the biggest until every character is counted.

The direct way builds the answer one block at a time. Count what is left, and find the character with the most copies. Write all its copies side by side, take them out of the string, and start again.

The picture below runs this on the fourth example, `s = "bananas"`. Its table gets a new row of counts each round. Watch what happens to the numbers down each column.

<figure data-figure="recount"></figure>

It is correct, because each round writes the biggest block still left. But every round reads the rest of the string again. With `n` characters, `k` of them different, that is up to `k` passes, or O(k × n) time. The string that is left and the output take O(n) space.

There are at most 62 different characters, so there are at most 62 rounds. The passes are still wasted work, as the table shows.

## Count once, then sort the counts

Writing one block changes no other character's count. So the counts from the first pass stay true to the end, and one pass is enough.

The picture below makes that pass. Each different character gets a row, with one box for each copy. Watch the scattered copies of `a` gather in one place.

<figure data-figure="count"></figure>

A table that finds a count by its character like this is called a hash map.

The rows are the blocks already. They only need the right order. So sort them by length, longest first, and write each one out in full. In the next picture, notice how little there is to sort.

<figure data-figure="write"></figure>

### Why it is correct

Each character is written once, with all its copies together, so it has exactly one block. The blocks are written from longest to shortest, so no block is followed by a bigger one. Tied characters may come in either order, so the sort needs no second rule.

Sort the different characters, not the string itself. Take `s = "x9x9y"`, the second example, where `x` and `9` both have two copies. Sorting all five characters by count alone sees four equal ones. It may leave them as `x9x9`, which breaks both blocks.

Count the string exactly as it is given. On `s = "aAbBaA"`, turning everything to lowercase first merges `a` with `A`. The answer then holds the wrong characters.

### Cost

Counting reads each character once, which is O(n). Sorting the `k` different characters takes O(k log k), and `k` is at most 62 here, however long the string is. Writing the blocks adds `n` characters in total. So the whole thing is O(n) time.

The output takes O(n) space. The counts and the sorted blocks hold at most 62 entries each.
