## Count the factors of 5 one number at a time

A trailing zero in base ten needs one factor of 2 and one factor of 5. Among the numbers from 1 to `n` there are always more factors of 2 than of 5, so the count of factors of 5 decides the answer.

Go through each number from 1 to `n` and count how many times 5 divides it. For 25 that is two, and for 50 it is also two. Add the counts. This takes O(n) time (the extra divisions add up to about n/4 more) and O(1) space. It is correct, and for `n` up to 10,000 it is a small amount of work.

## Add n over each power of five

A multiple of 5 gives one factor of 5. A multiple of 25 gives a second one, a multiple of 125 a third, and so on. So add up `n // 5`, `n // 25`, `n // 125`, and so on, while the divisor is at most `n`. Each factor of 5 is counted exactly once. This takes O(log n) time and O(1) space.

Take `n = 30`. The divisor goes 5, then 25, and then 125 is too large to count:

| Divisor | 30 divided by it | Running total |
|---|---|---|
| 5 | 6 | 6 |
| 25 | 1 | 7 |

The answer is 7.
