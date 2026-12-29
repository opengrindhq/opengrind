## Try every word at every position

The cheapest word that fits is not always worth taking. It may leave a rest that is expensive, or one that can't be split at all.

The picture below runs that shortcut on `abc`, with the words `a`, `bc`, `ab` and `c` costing 1, 10, 2 and 1. Watch what the first word leaves behind.

<figure data-figure="cheapest"></figure>

So we can't pick by a word's cost alone. We need its cost plus the lowest cost of the rest.

The direct way is to try them all. At a position, try each word that starts there and ask the same question about the rest. Keep the lowest total. When two totals tie, add their counts.

The next picture does this on `aaa`, where `a` costs 2 and `aa` costs 3. Watch the two orange boxes.

<figure data-figure="tries"></figure>

This is correct, because every split has a first word, and we try every one. But both orange boxes split the string from position 2, and the work is done twice.

In a longer string these repeats multiply. With the words `a` and `aa`, each extra letter makes about 1.6 times the work. With more words the growth is faster, up to about 2ⁿ calls for `n` letters. Each call tests every word, so the time is O(2ⁿ × W), where `W` is the total length of the words. The calls in progress take O(n) space.

## Walk a tree of the words and keep one answer per position

The best way to split the rest doesn't depend on which words came before it. So work it out once for each position, and save two numbers: the lowest cost from there to the end, and how many splits reach it.

Fill these boxes from right to left. A word that starts at `i` leaves a rest further right, so its box is already final. The end of the string costs 0, in 1 way. That way is to take nothing more.

This is dynamic programming: each answer is built from smaller answers already saved.

### Finding the words that start here

Testing all 1,000 words at each of 2,000 positions could read 40 million letters. Many of those reads repeat, because words such as `cat` and `cats` begin alike.

So put the words into one tree of letters, called a trie. Words that begin alike share a path. The picture below adds the words of the first example, `catsup`, one at a time.

<figure data-figure="build"></figure>

Now one walk from the top finds every word that starts at a position. Read the string letter by letter and move down. A cost on a node means a word ends there. When no node matches the next letter, no longer word can match either, so stop.

### Filling the boxes

At each word's end, add its cost to the box just after it. Three things can happen:

- The total is lower than the best so far. Replace the cost, and replace the count with the count of the rest.
- The total ties. Add the count of the rest.
- The total is higher, or the rest can't be split. Change nothing.

Step through the first example. Watch position 0: its cheapest word leads nowhere, and two dearer words tie.

<figure data-figure="walk"></figure>

### Why it is correct

Every split from a position begins with exactly one word, and the walk finds each word that fits. So no split is missed, and none is counted twice.

A tie adds the whole count of the rest, not 1. The word goes in front of every cheapest split of the rest. On `abcabc`, adding 1 for a tie counts 3 splits instead of 4.

### Cost

As before, `W` is the total length of the words. Let `L` be the longest word, at most 20 letters. Building the tree reads each word once, which is O(W). Each walk stops after at most `L` letters, so filling the boxes takes O(n × L). That is about 40,000 steps here, in place of 40 million.

The tree takes O(W) space and the boxes take O(n).
