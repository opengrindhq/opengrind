## Check every substring

A balanced substring has an even length, and it must be a block of zeros followed by a block of ones, or the other way round. So try every start and every even end. Build the substring and compare it with those two shapes. Count the ones that match.

This is correct, but it builds and compares about n²/4 substrings, each up to n long: O(n³) time, O(n) space. It is fine for a short string and far too slow at the limit.

## Count the blocks and pair the neighbours

Split the string into blocks of equal digits. Look at two neighbouring blocks, say a block of `a` zeros and a block of `b` ones. Each balanced substring that crosses the boundary between them takes the same number of digits from each side. So the number of them is the shorter block's length, `min(a, b)`. A balanced substring cannot sit inside one block, since a block holds only one digit, so every balanced substring is counted at exactly one boundary.

Walk through `s = "0001111100"`. The blocks are 3 zeros, 5 ones and 2 zeros.

- The first boundary gives `min(3, 5) = 3`: 01, 0011 and 000111.
- The second boundary gives `min(5, 2) = 2`: 10 and 1100.

The total is 5.

The loop reads each character once and keeps only the lengths of the last two blocks: O(n) time, O(1) space.
