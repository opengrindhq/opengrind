## Check every substring

Fix a start, extend the end one letter at a time, and keep a count of each letter. Whenever every letter in the run has a count of at least k, record its length. Trying every start covers every substring. With a string of 10,000 letters that is about 50 million checks, each reading up to 26 counts, so this is O(26 · n²) time and O(26) space.

## Split at weak letters

Look at the letters of the whole string. If every letter that appears reaches k times, the whole string is valid and is the answer. Otherwise pick a letter that appears fewer than k times. No valid substring can contain it, so cut the string at every copy of that letter. Each piece is a smaller version of the same problem, so solve each one the same way and keep the longest answer.

Each recursive call removes one letter type from the piece it works on, so the recursion goes at most 26 levels deep. Each level reads the string once for each letter, so the total time is O(26 · n). The pieces and counts take O(n) space.

Walkthrough on `s = "ppqqqpppr"` with `k = 2`:

- The counts are p = 5, q = 3, r = 1. The letter r is below 2, so cut at r.
- The pieces are `ppqqqppp` and the empty string.
- For `ppqqqppp` the counts are p = 5 and q = 3, both at least 2, so the whole piece is valid: length 8.
- The empty piece gives 0.

The answer is 8.
