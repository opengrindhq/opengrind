## Try every one-letter change

A plain lookup can say whether a word is stored. This question asks something else: is a stored word exactly one letter away?

The direct way is to make every word that one change can give. Replace each letter in turn with each of the other 25 letters. Look each new word up in a hash set, which finds a word in one go however many are stored.

The picture below searches for `hand` in the third example. Each row replaces one letter, and each cell is one changed word.

<figure data-figure="every-change"></figure>

It is correct, because a match is by definition one of these words. One cell in each row is skipped: the letter that is already there. Looking that one up would find the search word itself, with nothing changed.

A word of length L has 25 × L changed words. Making and looking up each one reads L letters. So a search takes O(26 × L²) time, about 250,000 steps for a word of 100 letters. The set holds every stored word, so its space is the total number of letters.

Nearly all of those made-up words are not stored. There are at most 100 stored words, so start from them instead.

## Compare with each stored word of the same length

Lay the search word over a stored word, letter on letter. If they differ in exactly one place, changing that letter turns one into the other. If they differ in two, a single change can't fix both. So the number of places that differ decides everything.

In the picture below, watch the last column. The search ends at the first count of 1.

<figure data-figure="lay-over"></figure>

Two things save work. A word of another length is skipped at once, since a change never adds or removes a letter. And a comparison stops at the second difference, because the rest of the word can't bring the count back down.

### Zero is not one

The count must be exactly 1, not "at most 1". A count of 0 means the stored word is the search word itself, and nothing was changed.

The picture below searches for `hold`, which is stored. Every other word differs in two places or has another length, so the answer is false.

<figure data-figure="only-itself"></figure>

Accepting a count of 0 returns true here, and in the test `exact-match-trap`. But don't return false as soon as you meet the search word in the list. In the third example, `hand` is stored and `hard` still matches it.

### The length check

Suppose the code compares only the letters both words have, and never checks the length. In the test `length-trap`, `cat` is stored and the search word is `cart`. Letter by letter, `c` and `a` agree, then `t` meets `r`. That counts 1, so the code returns true. But no single change turns four letters into three.

### Cost

A search reads at most L letters of each of the D stored words, so it takes O(D × L) time. At the limits that is 100 × 100 = 10,000 letters, against 250,000 steps for trying every change. The space is the stored words, plus one count.

With a million stored words the first approach would win, since its cost doesn't depend on how many are stored.
