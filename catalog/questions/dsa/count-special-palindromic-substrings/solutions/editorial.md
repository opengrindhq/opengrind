## Check every substring

A special palindrome is easy to recognise, but a long string has far too many substrings to look at.

The plain way looks at them all. Take every start and every later end, and compare each letter with the first one. Every letter must match it. A letter at the exact middle of an odd length may differ. That one rule covers both kinds: `aaa` and `aba`.

The picture below checks the first example, `aabaa`. In the grid, the row is where a substring starts and the column is where it ends. Each step settles one cell.

<figure data-figure="every-substring"></figure>

It is correct, because no substring is skipped. But 10,000 letters have about 50 million substrings, and one check may read the whole substring. That is O(n³) time and O(1) space. We need to count many substrings at once.

## Blocks of equal letters

Look at what a special palindrome is made of. It is one stretch of a single letter, or two such stretches with one different letter between them. So we don't need the letters one by one. We need the stretches.

Group the string into blocks. Each block keeps its letter and its length. The picture below does this for `aaabaabc`.

<figure data-figure="blocks"></figure>

Writing a string as letters and their counts is called run-length encoding.

### Inside one block

Take a block of `L` equal letters. Any two different positions in it are the two ends of a substring of one repeated letter. There are `L × (L - 1) / 2` such pairs, so we add that number and compare nothing.

Watch the grid in the next picture. A block of three fills a whole triangle of cells in one step.

<figure data-figure="inside-blocks"></figure>

### Around a different middle

Now one different letter sits in the middle. The letters beside it differ from it, so the middle is a block of length one. The blocks on its two sides must hold the same letter.

Then the palindromes grow outward: one letter from each side, then two, and so on. They stop when the shorter block runs out. So this middle adds the shorter of the two lengths.

The picture below tries each middle. The first works and adds 2. The second has the right neighbours but is two letters long. The third is one letter, but its neighbours differ.

<figure data-figure="middles"></figure>

### Why nothing is missed or counted twice

A substring of one letter sits inside exactly one block. A substring with a different middle has exactly one middle. So each special palindrome is counted once, in one of the two sums.

Both neighbours matter. On `aaabaa`, adding only the left block's length gives 7, but the answer is 6: the third `a` on the left has no partner on the right. The middle's length matters too. On `aabbaa`, letting `bb` be a middle gives 5, but the answer is 3.

### Cost

One pass builds the blocks, and two more passes read them. That is O(n) time. A string with no repeats has as many blocks as letters, so the blocks take O(n) space.
