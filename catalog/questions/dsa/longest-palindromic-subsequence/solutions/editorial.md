## Try every subsequence

The palindrome can skip letters anywhere, so there is no one place to look for it.

The plain way is to try everything. Each letter is kept or deleted, and the letters kept, in order, are one choice. Read each choice backwards. If it reads the same, it is a palindrome. Keep the longest length found.

The picture below runs this on a string of three letters. Watch the two lower rows: a choice is a palindrome only when they show the same letters.

<figure data-figure="every-choice"></figure>

This is correct, because the answer is one of the choices. But each extra letter doubles their number, so `n` letters give 2^n of them. Each takes `n` steps to build and reverse. The time is O(2^n · n), which never finishes for 1,000 letters. The space is O(n), for the choice being checked.

## Fill a table over every piece

Look only at the first and last letter of the string. If they are the same, keep both, and solve the piece between them. If they differ, no palindrome can keep both, so drop one end or the other. Either way, what is left is the same question on a shorter piece of the string.

So find the answer for every piece, and write each one down for the longer pieces to use. In a table, the cell in row `i` and column `j` is the longest palindrome in the piece from position `i` to position `j`.

- A piece of one letter has the answer 1. An empty piece has 0.
- If the ends match, take the cell one down and one left, which is the piece between them. Add 2.
- If the ends differ, take the larger of two cells. The cell below is the piece without its first letter. The cell to the left is the piece without its last.

Every cell reads the row below it and the cell to its left. So the code fills the bottom row first, and each row from left to right.

The picture below fills the table for the second example, one cell a step. Watch the purple cell, where each value comes from.

<figure data-figure="table"></figure>

The top right cell is the whole string, so it is the answer. Filling a table for every stretch of a string like this is called interval dynamic programming.

### Why each cell is right

When the ends match, keeping both never loses. Take a longest palindrome in the piece. If it uses neither end, both can be added around it. If it uses only one, make the other end that letter's partner, in place of any partner it had. The result is no shorter.

When the ends differ, a palindrome that kept both would start and end with different letters. So at least one end is not used. The two smaller pieces cover both cases.

### The traps

Dropping only the first letter when the ends differ loses pairs. On `abcbxa` it matches the two a's, then drops b, c and b while looking for an x. It returns 3, but the answer is 5, from `abcba`.

Looking for letters side by side answers a different question. On `abcxba` no two neighbours form a palindrome, so it returns 1. Skipping the x gives `abcba`, which is 5.

### The cost

There are about n²/2 pieces, and each cell reads at most three others. The time is O(n²). The table has `n` rows of `n` cells, so the space is O(n²).
