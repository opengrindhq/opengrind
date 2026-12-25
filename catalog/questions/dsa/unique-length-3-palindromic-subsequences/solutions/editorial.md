## Check every triple of positions

One palindrome can be picked in many ways, but it counts once. So finding palindromes is not enough. We must also know which ones we have already found.

The simplest way tries every three positions `i < j < k`. When the letters at `i` and `k` match, the three letters form a palindrome. Put it in a set, which keeps one copy of each. The answer is the size of the set.

The picture below runs this on `abacabdd`, one left end at a time. The grid has a cell for every palindrome its letters could make. The row gives the two ends and the column gives the middle.

<figure data-figure="every-triple"></figure>

Nothing is missed, because every triple is tried. But the first two left ends find all five palindromes, and the other six add nothing. A word of 100,000 letters has about 1.7 × 10^14 triples. That is O(n³) time, far too slow. The set never holds more than 26 × 26 palindromes, so the space is O(1).

## Check every pair of end and middle letters

A palindrome of three letters is fixed by two choices: the letter at both ends and the letter in the middle. So there are only 26 × 26 = 676 of them.

We can test each one. Read the word from the left and look for the end letter, then the middle letter, then the end letter again. Taking the first match each time is safe, because it leaves the most letters for the rest. If all three are found, add 1 to the total.

This settles the grid one cell at a time, with a read of the word for each cell. That is O(26² × n) time and O(1) space. For 100,000 letters it can take about 68 million steps. One read should settle more than one cell.

## Count the distinct letters between each letter's first and last copy

Fix the end letter, say `a`. A middle letter works when it has an `a` somewhere before it and another `a` somewhere after it. The word may hold many copies of `a`, so which two should be the ends?

<figure data-figure="widest"></figure>

The first and last copy are always the best choice. Any other two copies lie inside them, so every middle they allow is already there.

So one read between those two copies finds every middle for that end letter. Each different letter there makes one palindrome. Put them in a set, so that a letter which repeats counts once.

One pass over the word notes the first and last position of every letter. Then we take each letter in turn. In the picture below, watch the grid: each step settles a whole row.

<figure data-figure="first-to-last"></figure>

The rows give 3, 2, 0 and 0, so the answer is 5. It is the same green cells the triples found, with one short read for each letter.

### Why the count is right

Two different end letters never make the same palindrome, so the rows can be added up. Within a row, each different middle makes a different palindrome.

Three slips break this:

- Adding up the positions between the two copies counts a repeated middle again. On `aaaa` that gives 2, but only `aaa` exists.
- Leaving out the end letter as a middle loses palindromes such as `aaa`. On `aaa` that gives 0, not 1.
- Reading on to the end of the word goes past the last copy. On `abac` that gives 3, but only `aba` can be picked.

### Cost

The first pass reads each letter once. After that, each of the 26 end letters reads at most the whole word. That is O(26 × n) time, which is linear in the length of the word. The positions and the set hold at most 26 entries each, so the space is O(1).
