## Scan the word for each lowercase letter

A letter's two copies can sit anywhere in the word. When you meet a `b`, its `B` may be far ahead or already behind you.

The simplest way is to go and look. A special letter has a lowercase copy, so start from the lowercase letters. For each one, scan the whole word for its uppercase copy. If the scan finds one, count the letter. If the letter comes up again in lowercase, skip it, because it is already counted.

The picture below runs this on `KbaBkDb`. The word is written down the side and across the top, and each step works along one row.

<figure data-figure="scan-each"></figure>

The letters counted are `b` and `k`, so the answer is 2.

It is correct, because every special letter gets a scan that finds its uppercase copy. But a letter with no uppercase copy is scanned for again at each of its copies. A word of `n` letters, all `a`, costs `n` full scans.

So this is O(n²) time. It is O(1) space, since at most 26 letters are ever counted. A word of 50 letters makes that fine here. Still, each scan reads the same letters and remembers nothing.

## Compare the lowercase and uppercase letters

Every scan asks the same kind of question: is this letter anywhere in the word, in uppercase? One pass can answer that for all the letters, if it writes down what it sees.

Keep two sets. A set holds each value once, however often you add it. `lowers` gets the letters seen in lowercase, and `uppers` the letters seen in uppercase. Write an uppercase letter down in its lowercase form, so `B` goes into `uppers` as `b`. Then the two sets use the same names.

**A letter is special exactly when it is in both sets.** So the answer is the size of their overlap.

In the picture below, watch the two rows of boxes. Each letter of the word fills one box, and nothing is decided until the word has been read.

<figure data-figure="two-records"></figure>

### Why nothing is missed

Each letter of the word is recorded in the set for its case. So after the pass, a letter is in `lowers` if the word has it in lowercase, and never otherwise. The same holds for `uppers`. Being in both is the definition of special.

A repeated letter adds nothing to a set, so it can't be counted twice. On `kKkKkK` the answer is 1. Adding one for every lowercase copy would give 3.

The order of the copies doesn't matter either, because we compare only at the end. A shortcut that decides during the pass can get this wrong. The picture below counts a letter only when its lowercase copy was read first.

<figure data-figure="order-slip"></figure>

### Cost

The pass does constant work for each letter, so it is O(n) time. Comparing the sets takes at most 26 checks.

Each set holds at most 26 letters, however long the word is, so the space is O(1). The C++ and Java code uses two arrays of 26 true-or-false slots, one slot per letter, in place of the sets. The idea is the same.
