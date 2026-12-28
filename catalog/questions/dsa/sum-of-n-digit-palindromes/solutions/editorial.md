## Build every palindrome

The numbers are easy to describe, but there are a lot of them. For `n = 12` there are 900,000.

Still, start by adding them one at a time. We don't have to test every number. **The first half of a palindrome fixes the rest**, because the second half is the first half backwards. For `n = 4`, the half 12 gives 1221. For `n = 3`, the middle digit belongs to the half and isn't repeated, so 12 gives 121.

So go through every first half, build the number and add it. The picture below does this for `n = 2`. When it ends, read down the first two columns.

<figure data-figure="every-palindrome"></figure>

This is correct, because every palindrome has exactly one first half. The time is O(n × 10^(n/2)), since the half has about n / 2 free digits and each number takes O(n) to build. The space is O(n), for the digits of one number. Two more digits make it ten times slower.

## Digit pairs

In that picture, the tens digits added up to 45, and so did the ones digits. We could get the answer from the columns, without building a number.

**A sum of numbers is a sum of their digits, each times the place it stands in.** So ask how often each digit appears in a place. In a palindrome, a digit from the first half always stands in two places, so handle both at once.

The picture below lays out all 90 palindromes for `n = 4`. Watch the column, then the row. Their lengths say how often one digit appears.

<figure data-figure="digit-by-digit"></figure>

Each pair of places needs three facts:

- **How often each digit appears.** Fix the outer digit, and every other digit of the half is free. Fix an inner digit, and the outer one still has only 9 choices. The code gets both by dividing the number of palindromes by the choices for this digit.
- **What the digits add to.** 0 + 1 + … + 9 is 45. Leaving out 0 changes nothing.
- **What the two places are worth.** The digit at `i` from the left is also at `i` from the right.

When `n` is odd, the middle digit has no partner. It stands in one place, so it counts once.

### Why nothing is missed

Every place belongs to exactly one pair, or is the middle. Every palindrome is counted once for the digit it has there. So each digit of each number is added once, at its own value.

### Close misses

The usual slip is to treat all positions alike and let the first digit be 0. The picture below shows it on `three-digit-trap`.

<figure data-figure="leading-zero"></figure>

It returns 49950, but the answer is 49500. The outer digits hide the mistake, since extra zeros add nothing. The middle digits show it.

Counting the middle digit twice fails the same test, with 53550.

For `n = 1`, 0 is allowed. The answer is 45 with or without it.

The answer passes 32 bits from `n = 7`, so C++ and Java need a 64-bit integer. In JavaScript, `BigInt` keeps every digit exact.

### Cost

There is one pass for each pair of places, with a few multiplications each. That is O(n) time and O(1) space. C++ and Java work out each power of ten with a short loop, which makes O(n²) steps, at most a few dozen here.
