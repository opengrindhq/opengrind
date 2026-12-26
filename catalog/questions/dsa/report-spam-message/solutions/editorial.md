## Scan the banned list for each word

Counting to two is easy. The work is in asking, for every word of the message, whether it is banned.

The simplest way is to look. Take one word and compare it with the banned words from left to right. A match is one hit, and that word's scan stops. If the list ends first, the word is not a hit. As soon as there are two hits, return `true`.

The picture below walks the first example. The grid has a cell for every comparison that could be made. Watch `buy`: it takes a whole row to learn that it is not a hit.

<figure data-figure="scan-each"></figure>

This is correct, because a word is given up only after every banned word has been compared with it. But most words of a normal message are not banned, and each of those costs a full scan. With 100,000 words in each list, that can be 10 billion comparisons.

The cost is O(n × m) time, for n words in the message and m banned words. It takes O(1) space.

## Put the banned words in a hash set

Every scan walks the same banned list, and the list never changes. So we prepare it once. Put the banned words in a set, a collection that can say whether it holds a word without walking through all of them.

Then read the message from left to right. For each word, ask the set. A yes is one hit, and the second hit returns `true`.

The picture below runs this on the same example. Watch the grid: each lookup settles a whole row.

<figure data-figure="ask-the-set"></figure>

A set like this finds a word by its hash, a number worked out from the word's letters. It is called a hash set.

### Why the answer is right

The set holds exactly the words of `banned_words`, so its answer is the same as a full scan's. Each message word is asked about once and adds at most one hit. So the count is always the number of hits so far.

Two hits are enough whatever comes later, so stopping there is safe. If the message ends first, every word was checked and there were fewer than two hits. The next picture shows that on the second example.

<figure data-figure="one-hit"></figure>

### The trap: counting different words

It is tempting to collect the banned words you find in a second set, and ask whether it holds two. That loses repeats, as the picture below shows for a message with `sale` in it twice.

<figure data-figure="lost-copy"></figure>

The fix is to count hits in a number, one for each word of the message. Repeats in `banned_words` are different. The set keeps one copy of them, which is right: one message word is one hit, however often the list names it.

### Cost

Each banned word is added once, and each message word is looked up at most once. Both take constant time on average, and hashing a word reads at most 15 letters. That is O(n + m) time, about 200,000 steps where the scan could need 10 billion. The set holds up to m words, so it is O(m) space.

On a list of three banned words the set saves almost nothing. It pays off as the banned list grows.
