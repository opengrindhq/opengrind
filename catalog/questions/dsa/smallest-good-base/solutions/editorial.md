## Try every base in turn

You are asked for a base, and it can be as small as 2 or almost as big as `n`. Nothing in the digits of `n` tells you which.

Checking one base is easy, though. Divide `n` by the base, and the remainder is the last digit. Divide what is left, and you get the digit before it. If any remainder isn't 1, the base fails.

So start at base 2 and go up. The picture below does this for 121. Watch the bottom line: base 2 fails on its second digit, and base 3 gives only ones.

<figure data-figure="peel-digits"></figure>

It is correct, because every smaller base was tried first. But 100 is a row of ones only in base 99, so all the bases before it are tried and fail. When `n` is near 10^18, that can be 10^18 bases. One base takes at most log n divisions, so this is O(n log n) time at worst, and O(1) space.

## For each digit count, binary search the base

Don't guess the base. Guess how many ones there are.

A row of three ones in base `k` is worth `1 + k + k × k`. Each extra one adds the next power of `k`. The picture below lays out these totals for `n = 121`, one line for each number of ones.

<figure data-figure="ones-grid"></figure>

Two facts come out of it:

- Along a line, the total only grows. So each number of ones has at most one base that makes `n`.
- For the same total, more ones need a smaller base. So the longest row that works has the smallest base.

There are few lines to look at. In base 2, a row of 60 ones is already more than 10^18, so no answer has more than 59 ones. The code starts at 62, which is safely above that.

### Find the base for one line

A line can still have 10^18 bases. But its totals are in order, so try the middle base. If the total is over `n`, every bigger base is over too. If it is under, every smaller base is under. Either way, half the bases are gone. This is binary search.

The picture below does it for three ones and `n = 31`. Watch what happens to base 2.

<figure data-figure="halve-bases"></figure>

Five tries settle 29 bases. But the match, base 5, is the wrong answer for 31. Base 2 writes 31 as `11111`. A match for one row length is only the smallest base if no longer row matches.

### Start with the longest row

So search the lines from the most ones down to two, and return the first match. The picture below does this for 121.

<figure data-figure="longest-first"></figure>

The search always ends with an answer, because two ones match in base `n - 1`.

### Stop the sum early

The totals can be enormous. The first try near 10^18 asks for 62 ones in a base of about 5 × 10^17, a number with over a thousand digits. We only need to know that it is over `n`.

So `digitSum` returns `n + 1` as soon as the total passes `n`. It also checks `power > limit / base` before it multiplies, so no value overflows 64 bits. Without this, the sum for `n = 1000001000001` wraps around, looks small, and sends the search the wrong way.

### Cost

There are about 60 row lengths. Each takes at most 60 tries, and each try adds at most 62 terms. All three counts grow with log n, so this is O(log³ n) time: a few hundred thousand small steps at most. It keeps only a few numbers, so it is O(1) space.
