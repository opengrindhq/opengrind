## Scan every word on each call

Checking one word is easy: look at how it starts and how it ends. The hard part is the count. There can be 10,000 words and 10,000 calls about them.

The simplest way is to keep the list. On each call, try every word in index order. When a word starts with the prefix and ends with the suffix, remember its index. A later fit has a larger index, so it replaces the earlier one. If no word fits, the answer stays `-1`.

The picture below runs the second example. It has a row for each call and a column for each word, and each step fills one cell.

<figure data-figure="scan"></figure>

It is correct, because no word is skipped. But three calls on three words already take nine checks. With `W` words, one call takes O(W) time, and `Q` calls take O(W × Q). At the limits that is 100 million checks, which is too slow. The list itself takes O(W) space.

Look at what repeats. The words never change, yet every call asks each of them the same kind of question.

## Record every prefix and suffix pair up front

Turn the question round. Instead of asking which words fit a call, ask which calls a word can fit.

There are few of them. A word has at most 7 letters, so it has at most 7 prefixes and 7 suffixes. That makes at most 7 × 7 = 49 pairs. So we can write down every pair of every word before the first call.

### Fill in the pairs

Keep the answers in a hash map, a store that finds a value by its key. The key is a prefix and a suffix, and the value is the largest index of a word that has both.

Go through the words in index order. For each pair a word has, store the word's index. If the pair is there already, the new index replaces the old one.

The picture below draws the map as a grid, with a row for each prefix and a column for each suffix. Watch the row for `a`: `ab` writes 0 there first, and then `aab` replaces it with 1.

<figure data-figure="build"></figure>

### Answer a call

A call puts its prefix and suffix together into a key and reads one value. If the key was never stored, no word fits, and the answer is `-1`.

<figure data-figure="lookup"></figure>

The scan made nine checks for these three calls. Here each call reads one cell, however many words there are.

### Why it is correct

A word fits a call exactly when the call's prefix and suffix are one of the word's pairs. Every word stores all its pairs, including those whose two parts overlap. So each key is written by every word that fits it and by no other. The last of them to write has the largest index.

Two slips break this:

- **Joining the two parts with nothing between them.** The word `axbc` starts with `a` and ends with `bc`, which joins to `abc`. A call for `ab` and `c` joins to `abc` too, so it gets 0, but the answer is `-1`. The test `joined-keys` catches it. A mark that is never in a word, such as `#`, keeps the two parts apart.
- **Keeping the first index for a pair.** On the test `latest-wins` that returns 0, but the answer is 2.

### Cost

Building stores at most 49 pairs for each word, so it takes O(W × 49) time and the same space. For 10,000 words that is at most 490,000 writes. A call joins two short parts and does one lookup, which is O(1).

This works because words are short. A word of 1,000 letters would have a million pairs, far too many to store.
