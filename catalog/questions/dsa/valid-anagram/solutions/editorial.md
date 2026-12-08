## Sort both words and compare

Two words are anagrams exactly when their letters, sorted, come out the same. Sort each word and compare the results. Sorting costs O(n log n) for the longer word, and the comparison is O(n). The extra space is the sorted copies, O(n). This is correct and easy to read. At the limit of 50,000 letters it still runs fine, but it does more work than the question needs.

## One tally per letter

Only the counts matter, not the order. Keep 26 tallies, one for each letter. Go through the first word and add one to the tally of each letter. Then go through the second word and take one away for each letter. If the words match, every letter's tally is back at zero. If any tally is not zero, the counts differ.

This reads each word once, so the time is O(n + m). The tallies take a fixed 26 slots, so the extra space is O(1).

Walk through `s = "listen"` and `t = "silent"`. After the first word, each of the letters `l`, `i`, `s`, `t`, `e`, `n` has tally 1. The second word takes away one of each: `s`, `i`, `l`, `e`, `n`, `t`. Every tally ends at zero, so the answer is `true`. If `t` had an extra `e`, the tally for `e` would end at -1 and the answer would be `false`.
