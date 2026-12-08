## Match each letter against the other words

Walk the letters of the first word. For each letter, check whether every other word still has a copy of it. If every word does, take one copy out of each of those words and keep the letter. Taking the copies out is what makes repeats count correctly.

Each letter is checked against each word, and each check and removal scans a word of up to `L` letters. That is O(m·L²) time for `m` words of length `L`, and O(m·L) space for the copies.

## Count each word, keep the smallest count per letter

Build a table of 26 counts for each word. Start with the first word's table. For every other word, replace each count with the smaller of the two. What is left is the number of copies each letter has in every word. Write each letter out that many times.

Counting reads every letter once, and each word then costs 26 steps for the minimum. The total is O(S + 26·m) time, where `S` is the total length of the words, and O(26) space.

On the first example, `words = ["apple", "pear", "maple"]`:

| Letter | apple | pear | maple | Smallest |
|---|---|---|---|---|
| a | 1 | 1 | 1 | 1 |
| e | 1 | 1 | 1 | 1 |
| l | 1 | 0 | 1 | 0 |
| p | 2 | 1 | 1 | 1 |

The answer has one a, one e and one p. The letter l is missing from pear, so it drops out.
