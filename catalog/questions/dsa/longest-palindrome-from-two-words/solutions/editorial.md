## Try every outer pair

The palindrome has to use both words. Its letters can skip, and nothing says where one word's part should end.

Look at its two ends. The first letter comes from `word1`, and the last comes from `word2`. In a palindrome these two are equal. Once we have picked them, both words are used, so the letters between may come from either word.

So try every pair, one letter from each word. If the two differ, no palindrome has those ends. If they match, find the longest palindrome the letters between can make, and add 2. With no letters between, that is 0.

The picture below runs this on the first example, `abb` and `ab`. The bracket shows the letters between.

<figure data-figure="outer-pairs"></figure>

The two a's show why the middle is free. The letters between them are `bb`, both from `word1`. Matching letters only across the two words would miss that pair and return 3 here, but the answer is 4.

This is correct, because every possible pair of ends is tried. But two words of 1,000 letters have up to a million pairs, and each middle is worked out from scratch. With `n` letters in total, that is O(n⁴) time and O(n) space. It is far too slow.

## One table for every stretch

The middles overlap. The letters between one pair lie inside the letters between a wider pair, so the same work is done again and again.

So join the words into one string, and work out the longest palindrome in every stretch of it once. In a table, the cell in row `i` and column `j` is the stretch from letter `i` to letter `j`.

- One letter gives 1. No letters give 0.
- If the two ends match, add 2 to the stretch between them. That is the cell one down and one left.
- If they differ, one end must go. Take the larger of the cell below and the cell to the left.

Every cell reads the row below it and the cell to its left. So the code fills the bottom row first, and each row from left to right.

Only one kind of cell may be the answer: its ends match, with the first in `word1` and the last in `word2`. The picture below colours those green. Watch the orange cell, which is a match inside one word. It can't be the answer, but a green cell reads it later.

<figure data-figure="stretches"></figure>

Solving every stretch of a string from the shorter stretches inside it is called interval dynamic programming.

### Why nothing is missed

Every palindrome we may build has one letter of each word at its ends. That pair has its own cell, and the cell adds 2 to the best middle. So the largest green cell is the answer.

When two ends match, keeping both never loses. If the best palindrome uses neither end, add both around it. If it uses one, make the other end that letter's partner. The result is no shorter.

### The trap

The top right cell covers the whole joined string, so it is tempting to return it. But it doesn't know where one word stops. On `abba` and `zzz` it holds 4, from `abba` alone. No letter of `word1` is in `word2`, so the answer is 0.

### The cost

There are about n²/2 stretches, and each cell takes constant work. That is O(n²) time. A row reads only itself and the row below, so the code keeps two rows, which is O(n) space.
