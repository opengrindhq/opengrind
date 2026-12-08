## Extend from every start

Every stretch begins at some position. For each position, walk right while the letters match the letter at that position, and record how far the walk went. Keep the largest distance seen.

This is correct, because the longest stretch is found when the walk starts at its first letter. It is slow, though. In the worst case, where every letter is the same, the walks cover about n²/2 letter checks. For 500 letters that is still small, but the same letters get checked again and again. O(n²) time, O(1) space.

## Count the current run

Walk the string once and keep a count of the stretch you are in. When the next letter matches the current one, the count grows by one. When it differs, a new stretch starts at a count of one. Keep the largest count seen.

On `aabbbbcd` (the first example):

| Position | Letter | Count of this stretch | Best so far |
|---|---|---|---|
| 0 | a | 1 | 1 |
| 1 | a | 2 | 2 |
| 2 | b | 1 | 2 |
| 3 | b | 2 | 2 |
| 4 | b | 3 | 3 |
| 5 | b | 4 | 4 |
| 6 | c | 1 | 4 |
| 7 | d | 1 | 4 |

The answer is 4. The loop makes one step per letter after the first, so O(n) time, and only two numbers are kept, so O(1) space.
