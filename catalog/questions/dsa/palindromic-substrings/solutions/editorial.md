## Check every piece

Try every start and end. Compare the two outer letters, then the next pair inward, and keep going while they match. If the walk reaches the middle, the piece is a palindrome. This is simple and correct. It is O(n³) in the worst case. It grows quickly with the length, and a string of one repeated letter is its worst case. Use it as a first idea, then move on.

## Grow outward from each middle

Every palindrome has a middle. An odd-length one has a single letter in the middle, and an even-length one has a gap between two letters. There are 2n − 1 such middles in a string of length n.

From each middle, start with the letter or gap itself. Each time the two ends match, count one palindrome and step both ends outward. Stop at the first mismatch or at the ends of the string. Every palindrome is found from exactly one middle, and each step costs one comparison, so the total is O(n²) with O(1) extra space.

Take `abba`. The middles are `a`, the gap after it, `b`, the gap between the two `b`s, `b`, the gap after it, and `a`:

| Middle | Start | Matches found | Count |
|---|---|---|---|
| letter a (index 0) | 0, 0 | a | 1 |
| gap between a and b | 0, 1 | a and b differ: none | 0 |
| letter b (index 1) | 1, 1 | b | 1 |
| gap between the two b's | 1, 2 | b matches b, then a matches a | 2 |
| letter b (index 2) | 2, 2 | b | 1 |
| gap between b and a | 2, 3 | b and a differ: none | 0 |
| letter a (index 3) | 3, 3 | a | 1 |

The total is 6: four single letters, `bb` and `abba`.
