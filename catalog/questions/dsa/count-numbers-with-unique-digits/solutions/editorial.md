## Check every number

It is easy to tell whether one number repeats a digit. The trouble is how many numbers there are: each extra digit gives ten times as many.

The simplest way is to check them all. Go through every number below 10 to the power `n`, write out its digits, and count it if no digit appears twice.

The picture below does this for `n = 2`, on a grid of the numbers below 100. Each step moves on to the next number that repeats a digit and crosses it out.

<figure data-figure="every-number"></figure>

This is correct, because no number is skipped. But `n = 8` means checking 100,000,000 numbers. Each check reads up to `n` digits, so the time is O(10^n × n). The space is O(n), for the digits of one number.

Look at the crosses, though. Every row from 10 on loses exactly one number. We could have known that without checking any of them.

## Count by length

A row of the grid holds the numbers that share a first digit. Only one second digit is ruled out: the one already used. That is true whichever first digit it is, so every row leaves the same number.

So we can count the grid with three additions: zero, the other one-digit numbers, and the two-digit numbers.

<figure data-figure="by-length"></figure>

The same idea works for any length, one place at a time:

- **The first place** has 9 choices. It can't be 0, because a number has no leading zero.
- **The second place** has 9 too. It loses the first digit but gains 0.
- **Each place after that** has one fewer choice than the place before, because one more digit is used.

Multiply the choices to count the numbers of one length. Going one digit longer takes one more multiplication, so we keep the last product and never start again.

The picture below runs this for `n = 3`. Each row is a length. Watch the crossed-out digits: they are what makes the choices shrink.

<figure data-figure="places"></figure>

Choosing in order, with no repeats, is called counting permutations.

### Why the count is right

Take any longer number with no repeated digit and remove its last digit. What is left has no repeat either. So each number is built exactly once: from the shorter number, by adding one unused digit.

How many digits are unused depends only on the length, not on which digits came first. That is why multiplying works. Each number also has just one length, so adding the lengths counts nothing twice.

The usual slip is giving the first place 10 choices. For `n = 2` that returns 101 instead of 91. It counts 0 a second time, and it counts 1 to 9 again as 01 to 09.

The other slip is losing zero. For `n = 0` the range holds only the number 0, so the answer is 1. Starting the total at 1 covers it.

### Cost

Each length takes one addition and one multiplication, so the time is O(n). We keep only the total, the last product and the number of unused digits, so the space is O(1).
