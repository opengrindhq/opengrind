## Count the 1 characters

Write `n` in binary as text and count the `1` characters. This is easy to get right, and it reads the input once per bit. It costs O(log n) time and O(log n) space for the text. Its only flaw is the extra space and the detour through text.

## Test each bit position

A number up to 2³¹ − 1 has at most 31 bits. For each position from 0 to 30, shift `n` right by that many places and add the lowest bit. This is O(31) time and O(1) space. The work is fixed, so it is quick, but it does the same 31 steps even when `n` has only a few 1s.

## Clear the lowest set bit

Subtracting one from `n` turns its lowest 1 bit into 0 and every 0 below it into 1. Combining that with `n` using AND leaves every other bit as it was, except the lowest 1, which is gone. Each step removes one 1 bit, so the loop runs once per 1 bit. This is O(k) time, where k is the number of 1 bits, and O(1) space.

Walk `n = 21`, which is `10101` in binary:

| Step | n before | n − 1 | n AND (n − 1) | Count |
|---|---|---|---|---|
| 1 | 10101 (21) | 10100 (20) | 10100 (20) | 1 |
| 2 | 10100 (20) | 10011 (19) | 10000 (16) | 2 |
| 3 | 10000 (16) | 01111 (15) | 00000 (0) | 3 |

The loop stops at zero, with a count of 3. The bit test gives the same answer by looking at each position in turn.
