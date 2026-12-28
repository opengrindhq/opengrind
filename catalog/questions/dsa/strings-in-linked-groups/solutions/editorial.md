## Compare every pair of words

Two words can be in one group and still be far apart. In the first example, xy and zq share no letter. They are in one group only because xz is linked to both.

So we need to find the links, and also keep track of the groups they build. The simplest way is to test every pair. Count the letters that only one of the two words has. There are three ways to be linked:

- 0 such letters: the words have the same letters.
- 1 such letter: add it to one word, or remove it from the other.
- 2 such letters and words of the same size: replace one with the other.

To store the groups, give each word a **parent**, at first itself. A word that is its own parent is a **root**, and it stands for its group. To find a word's root, follow parents until they end. To join two groups, point one root at the other.

The picture below tests every pair of the first example. Watch the crossed-out cells: those tests found nothing.

<figure data-figure="every-pair"></figure>

At the end, count how many words lead to each root. The number of roots is the first answer, and the largest count is the second.

### Cost

20,000 words make about 200 million pairs, and each test compares up to 26 letters. That is O(26 · n²) time, plus the walks to the roots, which is too slow. The space is O(n).

## Share a key, then join

We want to find the links of a word without looking at every other word. Think of a box for each possible set of letters, and put each word in its own box. A word can then drop each letter in turn and look in the box it lands on.

That finds every add and every remove. It misses the swaps. The picture below runs it on `swap-only`, which is `["ab", "ac"]`.

<figure data-figure="smaller-only"></figure>

Both words looked in box a, but neither had left anything there. So leave each word in the smaller boxes too. **Two words are linked exactly when they share a box.** In code, a box is a **key** in a hash map: the word's own letter set, or that set with one letter dropped. The map keeps the first word seen with each key.

The picture below uses the fourth example. It has only the letters a to d, so every possible box fits. Watch ab, the word that links two others.

<figure data-figure="boxes"></figure>

When a word finds a key already in the map, it joins the group of the word stored there. Groups are kept with parents and roots, as before. This structure is called **union-find**. The picture below shows those joins.

<figure data-figure="join"></figure>

The code stores a letter set as a **bitmask**, a number with one bit for each letter. Dropping a letter turns off one bit, so words with the same letters always get the same keys.

### Why it's correct

Linked words always share a key. If they have the same letters, they share all of them. If one has an extra letter, dropping it gives the other's own set. If they differ by a swap, both drop to the letters they have in common.

The other way round, take two words with the same key. Each is that set, or that set plus one letter. So one move is enough to turn one into the other, and no join is wrong.

One key is easy to forget. A one-letter word drops to the empty set, and k and m meet only there. Skip that key and `example-3` returns `[2, 1]`, but the answer is `[1, 2]`.

### Cost

A word has at most 26 letters, so it has at most 27 keys. That is O(26 · n) keys to make and look up. While finding a root, the code points each word it passes at its grandparent. This is **path halving**, and it keeps the walks short. The map can hold every key, so the space is O(26 · n) too.
