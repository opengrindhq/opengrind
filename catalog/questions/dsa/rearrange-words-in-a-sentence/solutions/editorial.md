## Bucket the words by length

Putting short words first is the easy half. Two smaller rules catch people out. Words of the same length must keep their order, and the capital must end up on a different word.

The slow way reads the whole sentence once for each length. The first pass takes the words with 1 letter, the next takes those with 2, and so on up to the longest word. It is correct, but every pass looks at every word again. Take one word of 50,000 letters and 25,000 words of one letter. That is 50,000 passes over about 25,000 words, or more than a billion looks.

One look at a word is enough, because its length already says which pass would take it. So make a bucket, which is an empty list, for each length from 1 to the longest. Read the sentence once and add each word to the end of its bucket.

The picture below does this for the first example. Watch what happens when `early` reaches a bucket that already holds `rises`.

<figure data-figure="fill-buckets"></figure>

Now the buckets hold the answer in pieces. Read them from the shortest length to the longest, and each bucket from its first word to its last. Join the words with single spaces.

<figure data-figure="read-buckets"></figure>

### Why the order is right

Take two words of different lengths. The shorter one is in an earlier bucket, so it is read first. Now take two words of the same length. They share a bucket, and the one that came first in the sentence was added first. Those are the only two cases, so every pair of words is in the right order.

A sort that keeps equal items in their old order is called a stable sort. Filling buckets this way is one. Your language's own stable sort, comparing only lengths, also gives the right order. It takes a little longer, O(w log w) comparisons for `w` words.

A sort that isn't stable can fail. Sorting `Cat sat on mat` by swapping the shortest word left to the front swaps `Cat` with `on`. That puts `Cat` behind `sat`, and the answer has them the other way round.

### The capital

The old first word has a capital, and it usually moves. The picture below shows what happens when nobody takes that capital off. The order is right, and the sentence is still wrong.

<figure data-figure="capital-left-on"></figure>

So make every word lowercase as it goes into its bucket. After joining, make the first letter of the result a capital. This also works when the first word stays first: it loses its capital and gets it back.

### Cost

Let `n` be the number of characters in `text`. Splitting, lowercasing and joining each touch every character a fixed number of times. There is one bucket for each length up to the longest word, so there are at most `n` to read. Together that is O(n) time.

The buckets hold a copy of every word, so the space is O(n) too.
