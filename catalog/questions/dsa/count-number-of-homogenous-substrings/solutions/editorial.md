## Extend from every start

Pick a starting letter. Walk right while the letters stay the same, and count one uniform substring for each step. Then move on to the next starting letter and do the same.

This finds every uniform substring, because each one begins at some letter and stops where the letters change. The trouble is a long run. A run of 100,000 equal letters is walked once from each start, which is about five billion steps. This is O(n²) time and O(1) space.

## Carry a running count

Look at each letter in turn. Every uniform substring ends at exactly one letter. So count, for each letter, how many uniform substrings end there.

If the letter matches the one before it, every uniform substring that ended at the letter before can be extended by this letter, and the letter also starts one new substring of its own. So the count is one more than before. If the letter is different, only the single letter itself is uniform here, so the count is 1.

Add the count to the running total at each letter, and take the total modulo 1,000,000,007. This is O(n) time and O(1) space.

Walk through `aaab`. The count at each letter is 1, 2, 3, 1, and the running total goes 1, 3, 6, 7. The answer is 7.
