## Split into words and try every start

The rule is about words, but the text arrives as one string of characters. A search through the characters can find `first` and `second` where no such words stand.

So begin by splitting the text at its spaces. That gives a list of words in order, and every comparison is now between whole words.

The plain way is then to try every place where a pair could begin. Call that place the start, `i`. Three words matter there:

- `words[i]` must be `first`.
- `words[i + 1]` must be `second`.
- `words[i + 2]` is the word to record.

The picture below runs this on the first example. Watch the three words that `i` looks at.

<figure data-figure="scan"></figure>

There is nothing faster to look for. Each start takes at most two comparisons, and any method has to read the text once.

Reading a few neighbours at a time, then moving on by one, is called a sliding window. This one is three words wide.

### Why it is correct

A pair is fixed by its start, so trying each start once finds each pair once. The starts go from left to right, so the recorded words are already in order.

After a pair is found, `i` still moves on by one word only. In `go go go go`, with both words `go`, pairs with a word after them begin at starts 0 and 1. A version that jumps past each pair records one `go`, but the answer has two.

### A pair at the end

The last two words of the list are never a start, because they don't have two words after them. The picture below shows a text that ends with a pair.

<figure data-figure="last-pair"></figure>

A loop that also tries start 5 finds the pair there and reads `words[7]`. The list ends at 6, so Python stops with an error.

In C++, write the limit as `i + 2 < words.size()`. With one word, `words.size() - 2` is not -1. Sizes are never negative there, so it becomes a huge number and the loop runs past the list.

### Searching the raw text

It is tempting to skip the splitting and search for `first`, a space, `second` and a space. The picture below runs that search.

<figure data-figure="raw-text"></figure>

`data good` ends in `a good`, so the search records `work` as well. Splitting first rules this out: `data` is compared as a whole, and it is not `a`.

### Cost

Let `n` be the number of characters in the text. Splitting reads each character once. The comparisons read no more than twice that in total, so the time is O(n). The list holds a copy of the words, so the space is O(n).
