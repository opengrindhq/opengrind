## Build the left half, then mirror it

A palindrome is fixed by its left half and, for an odd length, one middle letter. Count the letters first. Every letter must come in pairs, except at most one letter, which can sit in the middle. If two or more letters have an odd count, no palindrome exists.

Otherwise each letter contributes half its count to the left half. Build each arrangement of that half once, by trying each distinct letter that still has copies left. Then write the half, the middle letter if there is one, and the half reversed. Trying distinct letters, not each copy, is what keeps repeats out.

Walk-through on `aabbc`:

| Letter counts | Odd letters | Middle | Half counts |
|---|---|---|---|
| a 2, b 2, c 1 | c | c | a 1, b 1 |

The two arrangements of the half are `ab` and `ba`. Mirroring them gives `ab` + `c` + `ba` = `abcba`, and `ba` + `c` + `ab` = `bacab`.

Each palindrome costs O(n) to write, and each one is produced once, so the time is O(m * n), where m is the number of palindromes. The space is O(n) for the half and the recursion.

Trying every arrangement of the letters also works, but it checks n! orders and is far too slow at length 16.
