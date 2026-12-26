## Compare each query with each word

The strings look hard to compare, but their letters hardly matter. Each string comes down to one number: how many copies of its smallest letter it has. Call that number its count.

Take `queries = ["hello", "aab", "zzz"]` and `words = ["ab", "ba", "aaa", "c"]`. The picture below counts all seven strings. Watch `ba` and `hello`, whose smallest letter is not their first one.

<figure data-figure="one-number"></figure>

Counting the first letter instead looks similar and is wrong. For the query `b` and the words `bab` and `ccc`, it finds two copies of `b` in `bab`. The smallest letter there is `a`, with one copy. So only `ccc` beats the query, and the answer is 1, not 2.

Now do what the question says. For each query, go through every word, work out its count, and see if it is bigger than the query's.

<figure data-figure="every-pair"></figure>

This is correct, since it checks every pair. But look at the numbers in the rows: the words' counts are the same in every row. We work out each word's count again for every query.

With `Q` queries, `W` words and strings of up to `L` letters, that takes O(Q × W × L) time. At the limits it reads up to 40 million letters. The extra space is O(1), beyond the answer.

## Tally the counts once

A word's count never depends on the query, so work it out once. And a string has at most 10 letters, so a count is always between 1 and 10. The 2,000 queries can ask only ten different questions.

So we don't need the words themselves. We need how many words have each count. The picture below puts each word into a tally.

<figure data-figure="fill"></figure>

A query with count `k` needs the number of words above `k`. We could add up the tally after slot `k` for each query. It is simpler to work out that number for every `k` first, in a row called `bigger`.

Go from the top down. A count above `k` is either above `k + 1` or exactly `k + 1`. The first group is already in `bigger[k + 1]`, and the second is `tally[k + 1]`. Add the two.

No word here has a count above 3, so the first steps only carry a 0 down. Watch what happens at `k = 2`.

<figure data-figure="add-up"></figure>

Adding up from the end like this is called a suffix sum. Now each query works out its own count and reads one slot.

<figure data-figure="read-off"></figure>

### Why it is correct

Every word sits in exactly one slot of the tally. So `bigger[k]` includes each word with a count above `k` once, and no other word.

A word with count exactly `k` is left out, and that matters. For the query `aab` and the words `aa`, `aaa` and `b`, the word `aa` ties at 2. Only `aaa` beats the query, so the answer is 1. Counting ties would return 2.

Both rows have slots 0 to 11. A string of ten equal letters needs slot 10, and working out `bigger[10]` reads slot 11, which stays 0.

### Cost

Each word and each query is read once. The row of 12 slots is filled once, whatever the input. So the time is O(total length) of all the strings. The two rows take O(1) space, beyond the answer.
