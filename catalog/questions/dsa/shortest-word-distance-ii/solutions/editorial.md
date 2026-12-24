## Rescan the list on every question

Finding the smallest gap once is easy. The hard part is the count: up to 5,000 questions about the same 30,000 words.

Start with one question. Read the list from left to right, and remember the latest place of each of the two words. When you reach one of them, its nearest partner behind it is the latest one you passed. So measure that gap, and keep the smallest.

The picture below asks for the smallest gap between `tea` and `ham`. Watch how many words are read only to find out they don't matter.

<figure data-figure="rescan"></figure>

The answer is right, because every `tea` and every `ham` is measured against the nearest partner behind it. But each question costs O(n) time. With 5,000 questions on 30,000 words, that is 150 million reads. The object holds the list, so the space is O(n).

Most of those reads repeat. The list never changes, so `tea` stands in the same places every time we look.

## Keep each word's places and walk two lists

So look once. When the object is made, write down every index of every word. This is a hash map: you give it a word, and it gives back that word's list of places.

We read left to right, so each new index goes at the end of its list. Every list is in order without any sorting.

<figure data-figure="build"></figure>

Now a question needs only two short lists. We could measure every pair of places from them. But if two words fill half the list each, that is 225 million pairs for one question. Because the lists are in order, most pairs can be skipped.

Take the first `tea`, at 0, and the first `ham`, at 4. The `tea` is earlier, and every later `ham` is even farther from it. So this `tea` has met its best partner, and we can drop it.

That is the whole rule: measure the two places, then move on from the earlier one. Moving through two lists like this is called two pointers. In the picture below, watch the grid. Each step tints one pair and crosses out the pairs that went with the dropped place.

<figure data-figure="walk"></figure>

Four pairs are measured, and the other four are never looked at. The last `tea` isn't read at all.

The next question reads two lists of its own. The picture below asks two questions of one object, made from the first example.

<figure data-figure="reuse"></figure>

### Why nothing is missed

A place is dropped only when it is the earlier of the two. Its partner in that step is the nearest one after it. Any partner before it was dropped by an earlier step, and that step had already measured something at least as close.

When one list runs out, we can stop. Every place left in the other list lies after the last place dropped, so it is farther away than what we measured.

The direction matters. Suppose you move on from the later place instead. In the picture's example the walk goes from the `ham` at 4 to the `ham` at 5, and then `ham` runs out. It returns 4, but the answer is 1. The test `first-occurrence-trap` catches the same mistake.

Another near miss is to look only for a `word2` that comes after a `word1`. On the test `forward-only-trap` that returns 5, but the answer is 2.

### Cost

Making the object reads each word once, so it takes O(n) time. Every index is stored once, which takes O(n) space.

Say the two words appear `a` and `b` times. Each step drops one place, so a question takes O(a + b) time. For rare words that is a handful of steps. In the worst case two words fill the whole list, and a question still reads up to 30,000 places.
