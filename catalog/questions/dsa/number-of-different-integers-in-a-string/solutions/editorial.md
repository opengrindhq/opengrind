## Collect each run, strip its zeros, and count distinct

Read the word left to right. Whenever you reach a digit, the run of digits from there to the next letter (or the end of the word) is one integer. Read it to its end, then jump past it.

Drop the run's leading zeros so that 007 becomes 7. If the run is all zeros, keep a single 0, so that 0 and 00 both become 0. Add the result to a set. A set keeps each value once, so its size at the end is the number of different integers.

Take the word x9y09. The runs are 9 and 09:

| Run | Leading zeros dropped | Set after adding |
|---|---|---|
| 9 | 9 | {9} |
| 09 | 9 | {9} |

The set has one value, so the answer is 1.

Each character is read once, and each run is copied once to strip its zeros, so the work is linear in the length of the word. The set holds at most one entry per run, so the space is O(n) in the worst case.
