## Try every piece and its AND

Start at each position and extend the piece one number at a time. Keep a running AND of the piece. Each time the AND beats the best seen so far, record it along with the piece's length. When it ties the best, keep the longer length.

This checks every piece, so it is correct. It takes O(n²) time, since there are about n²/2 pieces, and O(1) space. For 100,000 numbers that is far too slow.

## Longest run of the largest value

An AND never gets bigger when a number is added to it, so any piece's AND is at most the smallest number in that piece. A single number reaches its own value. So the best AND is simply the largest number in the list.

A piece reaches that value only if every number in it is at least that value. No number can be bigger than the largest, so every number in the piece must equal it. The answer is the longest run of numbers side by side that all equal the largest value.

On the first example, `nums = [2, 6, 6, 1, 6]`, the largest value is 6. Scanning once:

| Number | Run so far | Best |
|---|---|---|
| 2 | 0 | 0 |
| 6 | 1 | 1 |
| 6 | 2 | 2 |
| 1 | 0 | 2 |
| 6 | 1 | 2 |

The answer is 2. The first pass finds the largest value, and the second counts the runs, so the total is O(n) time and O(1) extra space.
