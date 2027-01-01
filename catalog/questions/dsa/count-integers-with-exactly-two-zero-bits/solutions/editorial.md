## Check every number in the range

Testing one number is easy. Write it in binary and count the zeros. What's hard is that the range may hold a billion numbers.

Start with the plain way anyway: go from `low` to `high` and test each number. The picture below does this for 11 to 20. Watch how few rows turn green.

<figure data-figure="check-each"></figure>

Only 12 and 19 count. The other eight checks found nothing.

It is correct, because every number is looked at. But a number has up to 30 binary digits, and there may be 10^9 numbers. That is O((high − low + 1) log high) time, far too slow. The binary text takes O(log high) space.

## Build the numbers with two zeros

Numbers with exactly two zeros are rare. So don't search for them: build them, then ask which ones are in the range.

Take the numbers with five binary digits. The largest is `11111`, which is 31. To get exactly two zeros, clear two of those ones. The leading one must stay, or the number would no longer have five digits. That leaves four digits to choose from, and six ways to pick two.

<figure data-figure="five-digits"></figure>

Clearing a one takes away what that digit is worth. So each number is two subtractions, such as 31 − 4 − 8 = 19.

Now do the same for every length. The shortest is 3 digits, a leading one and two zeros: `100`. The longest is the length of `high`, because a number with more digits is larger than `high`.

The picture below runs this for 11 to 20. Blue marks the ones of the current length. Watch the two crosses move through the pairs: a crossed one becomes a zero. Each number built is checked against the range. It turns green if it counts and red if not.

<figure data-figure="build"></figure>

This small range needs ten numbers, as many as before. For the range 1 to 10^9, there are only 4,060 to build, in place of a billion to check.

### Why nothing is missed

Take any number with exactly two zeros. It has some length, and its zeros sit in two places below its leading one. The loops reach that length and that pair of places, so they build this number.

They also build it only once. A different length or a different pair gives a different number.

Two near misses are worth knowing:

- **Clearing the leading one.** The result is really a shorter number, and it may have the wrong number of zeros. On the range 29 to 38, which holds no answer, that mistake returns 2.
- **Leaving out the ends.** Both `low` and `high` belong to the range. For 4 to 4 the answer is 1, and a check for `value < high` returns 0.

### Cost

Let L be the number of binary digits in `high`. There are L lengths, and each has at most about L²/2 pairs. So the time is O(L³), which is O(log³ high). For `high` up to 10^9, L is at most 30, and the loops build at most 4,060 numbers.

Only a few numbers are stored at a time, so the space is O(1).
