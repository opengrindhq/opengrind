## Restart after each cut

Find the first letter that matches the one before it, drop it, and call the function again on the shorter string. When no neighbours match, return the string. Each call scans the string and copies it, and there can be up to n - 1 calls, so the total is O(n^2) time and O(n) space. For at most 1,000 letters that is about a million steps, which the limit allows. It is correct, and it is simple to reason about.

## Walk once and keep

Walk the string one letter at a time, with one recursive call per letter. Keep a letter unless it matches the letter just before it in the original string. A run of equal letters keeps only its first letter, which is exactly what the repeated removals leave behind. Each letter costs constant work, so the total is O(n) time and O(n) space for the output and the recursion.

Walk through `mississippi`. The letters m, i and the first s are kept. The second s matches the s before it, so it goes. The next i and s are kept, and the second s of that pair goes. Then i is kept, the first p is kept, the second p goes, and the last i is kept. The answer is misisipi.
