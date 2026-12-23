## Repeated string addition

We can't turn the strings into numbers, so we have to build the product digit by digit. The simplest tool we have is addition. Adding two strings is easy: go from the right, one digit from each, with a carry.

Multiplying is adding copies. For `15 × 27`, add 15 seven times to get 105. Then add 15 twice to get 30. The 2 counts tens, so put a zero after the 30 to get 300. The two rows add up to 405.

The picture below adds one copy of 15 at a time. Watch how many additions two short digits need.

<figure data-figure="copies"></figure>

It is correct, because it uses nothing but addition. A digit of `num2` needs up to nine additions, and each one walks a string of up to `n + m` digits. Here `n` and `m` are the lengths of `num1` and `num2`. That is O(m × (n + m)) time and O(n + m) space.

It passes, but nearly all the work is adding the same number again, and carrying again each time.

## Column sums

The times table already gives any two digits' product in one step. So the only question is where that product goes.

A digit's position says what it counts: ones, tens, hundreds. Ones times tens counts tens. Tens times tens counts hundreds. So **each pair of digits always lands in the same column, and nothing else decides it.** Moving one digit left, in either number, moves the product one column left.

Make `n + m` columns, numbered from the left. The digits at positions `i` and `j` go in column `i + j + 1`. Check it on the last digits: `(n - 1) + (m - 1) + 1` is `n + m - 1`, the last column.

The picture below puts each pair of `15 × 27` in its column. Watch the tens: two pairs meet there.

<figure data-figure="pairs"></figure>

The columns now hold 0, 2, 17 and 35. That is 200 + 170 + 35 = 405, so the value is right already. It just isn't written with one digit in each column.

Now carry, once, from right to left. Keep each column's last digit and add its tens to the column on the left.

<figure data-figure="sweep"></figure>

This is long multiplication, the method taught at school, with all the carrying left to the end.

### Why it's correct

Every pair of digits is multiplied once and counted at its true worth. Carrying swaps ten of one place for one of the next, so the value never changes. Going from the right means no finished column gets another carry. Column 0 needs no carry out: an `n`-digit number times an `m`-digit number has at most `n + m` digits.

Two slips are common:

- **Not carrying.** `19 × 19` has a column of 18 and another of 81. Written as they stand, the answer comes out far too long.
- **The zeros in front.** Drop them, but not all of them. For `0 × 98765` every column is zero, and dropping them all leaves an empty string. Return `0`.

### Cost

There are `n × m` pairs of digits, each with constant work, so the time is O(n × m). The carrying is one pass over `n + m` columns, which adds less. The columns take O(n + m) space.
