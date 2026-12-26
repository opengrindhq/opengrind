## Check the words one by one

Checking one word is easy. What's easy to get wrong is where its letters have to sit in `s`, and what to do with a word that repeats.

A prefix sits at the front of `s`. So write the word under `s`, lined up on the left, and compare each letter with the one above it. If every letter agrees, the word is a prefix. If one differs, it isn't, and no later letter can repair that.

The plain way is to do this for each word in the list and count the ones that agree. The picture below does this on the first example. Watch `fix`: it is inside `prefixes`, but not at the front.

<figure data-figure="walk"></figure>

This check is called a prefix check, and many languages have it built in. It is `startswith` in Python and `startsWith` in Java and JavaScript. The C++ code compares the front of `s` with the word directly.

### Every letter counts

In the first example, a word that fails already differs at its first letter. That is not always so. The picture below does the same check on `go`, `gopher` and `god`, with `s` equal to `gopher`.

<figure data-figure="late-miss"></figure>

Looking only at the first letter, or the first two, would count `god` and return 3. The answer is 2.

### A word longer than s

Take the third example, the word `zz` with `s` equal to `z`. The first letters agree, but the second `z` has no letter above it. So `zz` is not a prefix, and the answer is 0.

The built-in checks handle this. If you write your own loop, check the length first. A loop that stops when the shorter string runs out would count `zz`.

### Looking anywhere in s

It is tempting to ask whether `s` contains the word. That is a different question. The picture below shows that check on `b`, `bc` and `ab`, with `s` equal to `abc`.

<figure data-figure="anywhere"></figure>

It returns 3, but the answer is 1. Being found is not enough: the word must be found at position 0.

### Counting a repeated word once

Another slip is to collect the prefixes in a set, which keeps only one copy of each word.

<figure data-figure="once"></figure>

The question counts entries of the list, not different words. So each `x` adds 1.

### Why it is correct

Each entry is checked exactly once, and it adds 1 exactly when all its letters agree with the front of `s`. That is what being a prefix means. No entry depends on another, so the order of the list doesn't matter.

### Cost

With `n` words of at most `L` letters, the time is O(n × L). Each check stops at the first letter that differs. So at most 1,000 × 10 = 10,000 letters are compared.

There is nothing faster to look for. To count a word, you must read all of its letters, because any one of them could differ. The only extra memory is the count, so the space is O(1). The JavaScript code also builds a list of the words that pass, up to `n` of them.
