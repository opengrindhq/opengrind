## Scan the list for every position

A value belongs in the answer only if no other value appears more often. So we can't judge any value alone. We need the counts of all of them.

The simplest way takes each position in turn and scans the whole list for copies of its value. That gives one count per position. Take the highest, then count the positions that have it.

The picture below walks the first example, `[5, 5, 9, 9, 9, 2, 2]`. Watch how often a scan finds what an earlier one already found.

<figure data-figure="scan-each-position"></figure>

This is correct, because a value has one position for each of its copies. Counting positions therefore counts every copy.

For `n` numbers it makes `n` scans of `n` boxes, which is O(n²) time. The list of counts takes O(n) space. With at most 100 numbers that is about 10,000 checks, so it passes here. It would not on a list of a million.

## Count every value once, then add the top counts

The scan for the second 5 learns nothing new. If we remember each value's count, every box needs to be read only once.

A hash map does that. It stores a count under each value, and reaches it in one step on average. Read the list, and add 1 to the count of each number.

The picture below counts `[1, 1, 2, 2, 3, 3, 4]`. Watch the rows grow, and ask when it is safe to say which is the longest.

<figure data-figure="count-once"></figure>

It is safe only after the last box, since any later copy could make a row longer. Now take the top count and go through the rows once more.

<figure data-figure="add-top"></figure>

### Why it is correct

After one reading, each count is exact, because every box added 1 to one count. The top count is the largest of them. A value with that count has that many elements in the list, so its count is what it adds. Different values never share a box, so nothing is added twice.

When every value appears once, the top count is 1 and the answer is the length of the list. The same code handles that.

Two near-misses each forget part of the total:

- **Returning the top count.** On `[1, 1, 2, 2, 3, 3, 4]` it gives 2. Three values reach that count, so the answer is 6.
- **Counting the values that reach the top count.** On `[2, 2, 2, 2, 5, 5]` it gives 1, for the value 2. That value has four copies, so the answer is 4.

### Cost

Reading the list takes `n` steps. Finding the top count and adding take at most `n` steps each, one for each different value. That is O(n) time on average. The map holds up to `n` counts, so it takes O(n) space.
