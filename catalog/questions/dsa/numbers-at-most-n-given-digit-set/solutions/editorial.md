## List every number

Each place of a number can take any digit from the list, so there are a lot of numbers. The limit `n` cuts through the middle of them.

The simplest way is to write them all. Start with the one-digit numbers. Each number that is not above `n` counts, and it grows a longer one for every digit in the list. A number above `n` is dropped, because adding digits only makes it bigger.

The picture below runs this for digits 1, 2, 8 and 9 with `n` = 20. Green numbers count, and red ones are too big.

<figure data-figure="every-number"></figure>

It is correct, but it tests every number it counts. With all nine digits and `n` = 10⁹, that is more than 435 million. For `m` digits, it takes O(answer · m) time and O(answer) space. We need to count numbers without writing them.

## Count place by place against n

Numbers with fewer digits than `n` are easy. All of them are below `n`, so every place is free. With `m` digits in the list, there are `m` of length one, `m × m` of length two, and so on.

That leaves the numbers with exactly as many digits as `n`. Compare one with `n` from the left, as in the picture below. The first place where they differ settles it.

<figure data-figure="first-difference"></figure>

So once a number has a smaller digit than `n` at some place, everything after that place is free. If `k` places are left, they can be filled in `mᵏ` ways. We can add that whole block at once.

Now walk the digits of `n` from the left, looking only at numbers that still match `n`. At each place:

- A smaller list digit puts the number below `n`. Add the number of smaller digits × the ways to fill the rest.
- A bigger digit puts it above `n`, so it adds nothing.
- The same digit still matches, so move to the next place.

The picture runs this for `n` = 562. Watch the blocks turn blue, first a whole row and then part of one. If every place matches, `n` itself can be written, so add 1.

<figure data-figure="walk"></figure>

If a digit of `n` is not in the list, no number can match `n` past that place. Add the smaller digits there and stop. That happens at once for `n` = 300:

<figure data-figure="stop"></figure>

### Why nothing is missed

Every number below `n` of the same length has one first place where it differs. It is counted at that place and no other. That is why the matching digit must not be counted as smaller. Counting it on `all-digits-9` gives 10 where the answer is 9.

### The method: digit DP

Counting numbers one digit at a time, up to a limit, is called digit DP. After each place, the numbers built so far fall into two groups that matter:

- **Below:** already smaller than `n`. The next digit can be anything.
- **Matching:** the same as `n` so far. At most one number is in this group.

At the next place, the new "below" count is `below × m + smaller`, where `smaller` is added only while a match exists. For 562 it goes 1, 5, 15. Add the 12 shorter numbers and `n` itself: 28 again. Our code does the same sum, but multiplies each block out at once.

A harder rule needs one more thing remembered. If the digits must add up to a multiple of 3, split each group by the remainder so far.

### Cost

`n` has at most 10 digits, and each place checks the whole list. That is O(m · log n) time. The digits of `n` take O(log n) space.
