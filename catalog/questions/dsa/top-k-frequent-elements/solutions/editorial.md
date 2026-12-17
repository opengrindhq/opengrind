## Sort the values by count

Any value could turn out to be frequent. We can't tell which ones until every number is counted.

So count first. Walk the list once, and keep a table from each value to how many times it has come up. A table that finds a value by its key like this is called a hash map.

Then sort the values by their counts, highest first, and take the first `k`. The picture below runs this on the first example, `nums = [5, 9, 5, 2, 9, 5, 7]` with `k = 2`. Watch the last step, where the sort runs.

<figure data-figure="count-then-sort"></figure>

It is correct, because the sorted list starts with the most frequent values. But the sort also puts 2 and 7 in order, and nobody asked about them. When most values are different, sorting them costs O(n log n) time, which the question rules out. The table and the sorted list take O(n) space.

## Group the values by count

A sort compares values because it doesn't know where each one belongs. Here we do know. A list of 7 numbers can't hold any value more than 7 times, so every count is a whole number from 1 to 7.

That makes a count usable as a position. Make one bucket for each possible count, and drop each value into the bucket with its number. The picture below does this with the same counts. Watch that each value goes straight to its place.

<figure data-figure="place"></figure>

Sorting by using the key as a position is called bucket sort.

Now the most frequent values sit in the highest buckets. Open the buckets from the highest count down, and collect values until there are `k`. In the next picture, watch what is left when the reading stops.

<figure data-figure="read"></figure>

### Why nothing is missed

When we open a bucket, every bucket for a higher count is already open. So no value still waiting appears more often than the one we take. After `k` values, everything left has a lower count, because the question promises that the answer is unique.

The buckets must reach the length of the list. On `nums = [6, 6, 6, 6]`, the 6 has count 4 and needs bucket 4. Positions start at 0, so that takes five buckets. With only four, the program fails on the one value it should return.

### Cost

Counting reads each number once. Placing handles each different value once. Reading opens at most `n` buckets and takes `k` values. Each part is a single pass, so this is O(n) time.

The table and the buckets hold each different value once, and there are `n + 1` buckets. That is O(n) space.
