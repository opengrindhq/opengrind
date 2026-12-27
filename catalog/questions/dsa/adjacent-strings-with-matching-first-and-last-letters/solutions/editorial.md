## Check the first and last letters of each pair

Nothing here is hard to compute. What needs care is comparing exactly the letters the rule names, for every pair and no more.

### The plain way

A first try is to take each pair and read both words from start to end. Then we compare the first letters we saw, and the last ones. The answers are right, but most of the reading is wasted. With words of 100 letters, that is 200 letters read for one pair, and the work grows with every letter in the list.

### Two letters settle a word

The rule names only the first letter and the last letter of each word. The letters between them can't change any answer, so we never need to read them. A string gives us the letter at any position in one step. **So each pair costs at most two comparisons, however long its words are.**

The code walks a position `i` along the list. At each `i` it takes the pair `words[i]` and `words[i + 1]`, compares the letters, and adds one answer to `result`. The picture below runs this on `["apple", "ale", "egg", "ever"]`. Watch which letters get a colour: the grey ones never do.

<figure data-figure="walk"></figure>

### Where the walk stops

A list of `n` words has `n - 1` pairs, because the last word has no word after it. So `i` stops at `n - 2`. If the loop went on to the last word, `words[i + 1]` would be past the end of the list.

### Comparing only the first letters

It is easy to compare the first letters and forget the last ones. The picture below runs that version on the same words. Look at the last pair.

<figure data-figure="first-only"></figure>

A list as small as `["ab", "ac"]` catches it. Comparing only the last letters goes wrong in the same way. On `["level", "lever", "rover", "radar"]` it says that `lever` and `rover` match.

### Why it's correct

The loop visits every position that has a word after it, once each. So every pair gets one answer, and the answers come out in order. Each answer is true exactly when both comparisons succeed, which is the rule itself.

Two cases look special but need no extra code. In a one-letter word such as `x`, the first letter and the last letter are the same one, so we read it twice. And `Ab` and `ab` don't match, because comparing two letters already treats `A` and `a` as different.

### Cost

There are `n - 1` pairs, and each takes at most two comparisons. The time is O(n) for `n` words. We can't do better, since the result itself has `n - 1` answers to fill in.

The result takes O(n) space. Beyond it, we only keep the position and the two words being compared.
