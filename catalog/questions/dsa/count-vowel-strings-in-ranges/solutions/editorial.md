## Scan the range for every query

Testing one word is easy: look at its first and last letters. The hard part is that thousands of queries can ask about the same words.

The simplest way takes each query on its own. Go through the words from `l` to `r`, test each one, and add up those that count.

The picture below runs this on the first example. Each line of the grid is one query. Watch what the second and third lines do: every word they test already has a mark in the first line.

<figure data-figure="every-scan"></figure>

It is correct, because every word in the range is tested. It is slow, because nothing is remembered between queries. With 100,000 queries that each cover 100,000 words, that is 10 billion tests. The time is O(n · q), for `n` words and `q` queries. Beyond the answers, it needs O(1) space.

## Count up to each position once

Whether a word counts depends only on the word, never on the query. So we can test each word once and keep what we learn.

What should we keep? A list of yes and no would still have to be added up for every query. Keep a running count instead: `running[i]` is how many of the words before index `i` count.

The picture below fills it in one pass. A word that counts adds 1, and any other word adds 0. Each result goes one index to the right of its word.

<figure data-figure="build"></figure>

Now take a query `[l, r]`. The entry `running[r + 1]` counts every word up to and including index `r`. That is too many when the range starts later than 0. The extra ones are the words before `l`, and `running[l]` is exactly how many of those count. So the answer is `running[r + 1] - running[l]`.

The next picture answers the three queries this way. Blue is the count up to `r`, orange is the count before `l`, and the green words are the ones asked about.

<figure data-figure="subtract"></figure>

Stored totals like these are called prefix sums, because each one sums a prefix, the front part of the list.

### Why it's correct

The words up to `r` split into two groups with no overlap: those before `l`, and those from `l` to `r`. Take the first group's count from the whole, and the second group's count is left. The leading 0 makes this work when `l` is 0 as well, since no word comes before index 0.

### The trap: which entry to read

`running[r]` looks like the natural entry for `r`, but it counts only the words before `r`. The picture below makes that mistake on the same example. Its first answer is right by luck, and the other two are one too small.

<figure data-figure="stops-early"></figure>

### Cost

Each word is tested once, and a test looks at two letters however long the word is. Each query is two reads and one subtraction. That is O(n + q) time. The running counts take O(n) space.
