## Pick an unused letter at each position

Build each word from left to right. At the first position, try every letter that has not been used yet. Put it in, then fill the rest the same way. When the word is full, save it. Then take the letter back and try the next choice. Every word is one path through these choices, so each ordering of the pieces is produced exactly once. Repeated letters are kept as separate pieces, so a repeated word is saved once for each ordering that makes it.

There are `n!` words, each of length `n`, so writing out the whole list costs O(n * n!) time. The only extra memory is the current word and the used flags, so the space is O(n) besides the output.

Walk through `abc`. At the first position, try a. Then at the second, try b and then c, giving abc and acb. Take a back and try b first: bac and bca. Then c first: cab and cba. That gives 6 words, which is 3 times 2 times 1.

Removing repeats with a set at the end is a different task. Here each ordering counts, so `aab` gives 6 words, not 3.
