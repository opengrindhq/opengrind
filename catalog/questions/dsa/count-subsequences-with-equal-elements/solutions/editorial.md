## Scan for each value

Subsequences are counted by position, so a few equal elements make many of them. Five elements already give 31 non-empty subsequences, and each extra element doubles that, more or less.

The plain way is to list every subsequence and keep those whose elements are all equal. With 40 elements that is over a trillion lists. We need to count them without listing them.

Start with one value alone. Take the three 2s in the first example, `arr = [1, 2, 1, 2, 2]`. A subsequence made only of 2s is a choice of which copies to keep. Each copy is either left out or kept, so **every copy doubles the number of choices**. Step through the picture, and watch each level come out twice as wide.

<figure data-figure="each-copy-doubles"></figure>

So c copies give 2 to the power c choices. One of them keeps nothing, and the question doesn't count it. That leaves `2^c - 1` for each value.

A subsequence of equal elements holds one value only, so it never belongs to two values. The answer is the sum over the values.

Now we need c for each value. The first way needs no extra memory. At each position, look back for an earlier copy of the same value. If there is one, skip the position. If not, scan the whole array to count the copies.

<figure data-figure="scan-each-value"></figure>

It is correct, because each value is counted once, at its first position. But every new value costs a full scan. If all 100,000 elements are different, that is about 15 billion looks. The time is O(n²) and the extra space is O(1).

## Count each value, then combine

The scans keep rereading the same elements. A hash map, a table that finds a count by its value, gets every count from one pass.

<figure data-figure="count-copies"></figure>

Then go through the counts. For each one, start from 1 choice and double it once per copy. Take away the empty choice, and add the rest to the total. Watch the two rows below end in 3 and 7, which make 10.

<figure data-figure="choices-to-total"></figure>

### Why it's correct

Fix one value. Every set of its positions, kept in order, is one subsequence, and different sets are different subsequences. Doubling counts each set exactly once. The values share no subsequence, so nothing is added twice.

Three near misses each fail a test:

- **Returning the length** counts only single elements. On `[9, 9]` it gives 2, but keeping both makes a third subsequence, so the answer is 3.
- **Stopping at pairs** gives 7 on `[3, 8, 3, 3]`. It misses the choice that keeps all three 3s, like the far right box of the tree. The answer is 8.
- **Leaving the empty choice in** gives 2 on `[4]`, where the answer is 1.

The numbers grow fast. A value with 100 copies has a count of 31 digits. So take the remainder modulo `10^9 + 7` after every doubling and every sum. This changes nothing in the final remainder, and the numbers stay small.

### Cost

One pass counts the copies. The doubling loop then runs once per copy, and all the copies together are the n elements. So the time is O(n). The map holds one count for each different value, up to n of them, so the space is O(n).
