## Test every number

Write out each number with n digits, from 10 to the largest n-digit number, and check its neighbouring digits. A number is kept when every neighbouring pair is exactly k apart.

This is correct, and it is easy to write. It is also slow. For n = 9 there are about 900 million numbers to look at, far too many to check one by one.

Time is about 10 to the n, times n to check each number. Space is only the answer list.

## Grow the numbers one digit at a time

Start with the digits 1 to 9, since a number cannot begin with 0. Each round, look at every number built so far. Its last digit decides what can come next: the last digit plus k, and the last digit minus k. Keep each one that is still between 0 and 9, and add it to the end of the number. After n - 1 rounds every number has n digits.

Walk through n = 3, k = 9. The start list is 1 to 9. Round one: only 9 can grow, into 90 (9 minus 9). Round two: 90 has last digit 0, and 0 plus 9 gives 909. Only one number is left, 909.

Because each number has at most two ways to grow, the work is about n times the size of the answer. The answer for n = 9 is never large, so this does very little work.

When k is 0, the plus and minus options are the same digit. Use a set for the two options, or the same number is built twice.

Time is O(n × answers). Space is O(answers).
