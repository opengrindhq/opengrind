## Remove letters one at a time

For each word, copy `chars` into a pool. Walk the word's letters, and for each one remove a matching letter from the pool. If a letter is missing, the word can't be spelled. Otherwise add its length to the total.

This is easy to follow, but the pool is rebuilt for every word and each removal scans it. It takes O(W × L × C) time, where W is the number of words, L the longest word and C the length of `chars`. At these limits that is about ten million steps, so it is fine here, but it does more work than it needs to.

## Count the letters once

Tally the letters in `chars` once. For each word, tally its letters the same way. The word can be spelled exactly when, for every letter, the word needs no more copies than `chars` holds. Only 26 letters are possible, so each comparison is fixed work. The total time is O(C + total length of the words), and the space is constant for a fixed alphabet. This is the one to use.

On the first example, `chars = "pleaplm"` holds two p's, two l's, and one each of e, a and m. The word `apple` needs two p's and one each of a, l and e, so it fits and counts 5. The word `lamp` fits and counts 4. The word `pal` fits and counts 3. The total is 12.
