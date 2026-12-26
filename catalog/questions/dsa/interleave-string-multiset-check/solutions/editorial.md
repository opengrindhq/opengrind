## Sort and compare

The letters of `c` can come in any order, so we can't check it against `a` and `b` letter by letter. The order is in the way.

So take the order away. Put the letters of `a` and `b` together and sort them into alphabet order. Sort `c` too. Then compare the two sorted strings: if they are the same, return `YES`, otherwise `NO`.

The picture below does this on the first example.

<figure data-figure="sorted"></figure>

### Why it is correct

Sorting only moves letters. So two sides with the same letters, as many of each, sort to the same string. And two sorted strings that are equal must hold the same letters, as many of each.

### Cost

Let `n` be the total length of the three strings. Sorting takes O(n log n) time, and the sorted copies take O(n) space. That puts every letter in order, which the question never asks for.

## Add for a and b, take away for c

We only need how many times each letter is used. There are just 26 letters, so keep 26 counts in a list called `counts`, all starting at zero.

1. For each letter of `a` and `b`, add one to its count.
2. For each letter of `c`, take one away.
3. Return `YES` if every count is zero, otherwise `NO`.

The picture below runs this on the first example. Watch the counts rise with `a` and `b`, then fall back as `c` uses the same letters.

<figure data-figure="match"></figure>

### Why it is correct

At the end, each count is how many times `a` and `b` hold that letter, minus how many times `c` does. If `c` is missing a copy, the count stays above zero. If `c` has an extra copy, the count ends below zero. So every count is zero exactly when `c` matches.

The second example shows both at once.

<figure data-figure="differ"></figure>

Here `c` has the right length, three letters, and the answer is still `NO`. So comparing lengths is not enough. A wrong length needs no check of its own: the counts then can't all end at zero.

### The trap: which letters, not how many

It is tempting to compare only which letters each side uses. The picture below tries that on `AAB`, `B` and `AB`.

<figure data-figure="letter-set"></figure>

With counts, `A` and `B` would both end at 1, so the answer is `NO`.

One more trap: `c` may be `a` followed by `b`, unchanged. "Any order" includes that order, so the answer is `YES`.

### Cost

Each letter is read once, and changing its count is one small step. So the time is O(n), against O(n log n) for sorting. The final check reads at most 26 counts. The counts take the same 26 places for any input, so they need O(1) space. The code also joins `a` and `b` into one string, which takes O(n). Reading `a` and then `b` in two loops avoids that.
