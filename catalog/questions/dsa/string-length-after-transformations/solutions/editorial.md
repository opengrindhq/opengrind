## Count the letters, one transformation at a time

The string can grow far too long to write down. If every letter turns into 25, one letter becomes over 9 million after five transformations, and `t` can be a billion.

But we only need the length. What a letter turns into depends on that letter alone, not on its place or its neighbours. So the order never matters, and 26 counts say everything about the string.

The picture below runs the fourth example, `yzy` with 5 transformations. Each row holds the counts after one more transformation. Watch how a count is the sum of the counts that feed it.

<figure data-figure="count-letters"></figure>

The alphabet wraps, so a `z` puts its letters into columns `a` and `b`. The code gets that from `(letter + k) % 26`. A version that stops at `z` returns 1 on `wrap-trap-y`, where the answer is 3.

Two more details matter. The new counts go into a fresh list, or a letter could move twice in one transformation. And the counts are kept modulo `10^9 + 7` after every addition, which doesn't change the final remainder.

**Cost.** One transformation touches at most 26 × 25 pairs of letters. Counting the string reads it once, so the time is O(n + 26² × t), with O(26) space. For a billion transformations that is hundreds of billions of additions, which is far too slow.

## Tables for blocks of transformations

Every transformation follows the same rule. So instead of repeating it on the string, work out once what a whole block of them does to a single letter.

Write that as a table with 26 rows and 26 columns. Row `c`, column `d` says how many letters `d` one letter `c` turns into after the block. For a block of 1, the table comes straight from `nums`.

Now double the block. Halfway through, one letter has turned into a few letters, and its row says which. Each of those then goes through the other half on its own, and the table already has a row for it. So the new row is the sum of the rows of the halfway letters, each taken as many times as it appears.

Watch row `z` in the picture. The blue rows add up to the green one.

<figure data-figure="double-block"></figure>

Sizes 1, 2, 4, 8 and so on are enough, because every whole number is a sum of different ones. These are the 1 bits of `t` in binary. Five is 1 + 4, so the string uses the first and third tables and skips the second.

Using a table on the string is the same kind of sum. Take each letter's row as many times as the string holds that letter.

<figure data-figure="use-tables"></figure>

The last row is the same as the last row of the first picture, and it adds up to 12. The string went through two tables instead of five rounds.

### Why it's correct

Letters never affect each other, so the letters made by a block are the sum of what each letter makes alone. That holds for the string, and also for the letters one `z` has become halfway. The blocks used add up to exactly `t`. Their order doesn't matter, because every transformation is the same.

### The standard name

Building the doubled table this way is matrix multiplication, a table times itself. Reaching a power through 1, 2, 4, 8 is repeated squaring. Together they are called matrix exponentiation.

A product of two remainders can be near `10^18`. It needs 64-bit integers in C++ and Java, and `BigInt` in JavaScript.

### Cost

A billion is below 2^30, so there are at most 30 tables. Doubling one takes 26³ products, about 17,600. The time is O(n + 26³ × log t), roughly half a million products in all. Two tables are held at once, so the space is O(26²).
