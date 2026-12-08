## Try every divisor of the smallest value

Find the smallest and the largest values. The answer cannot be larger than the smallest value, so count down from it. The first number that divides both values is the greatest common divisor.

This is correct. The loop runs at most as many times as the smallest value, and values are at most 1000, so it is quick for these limits. It uses constant extra space.

## Euclidean method on the smallest and largest values

Scan the list once to get the smallest value `a` and the largest value `b`. Then repeat: replace the pair with `b` and `a mod b`. The two values keep the same greatest common divisor at every step, and the second value shrinks quickly. When the second value reaches zero, the first value is the answer.

The scan costs O(n) time. The Euclidean loop takes O(log(max)) steps, so the total is O(n + log(max)) time and O(1) space.

Walk-through with `nums = [14, 21, 35, 7, 28]`:

| a | b | a mod b |
|---|---|---|
| 7 | 35 | 7 |
| 35 | 7 | 0 |
| 7 | 0 | stop |

The answer is 7.
