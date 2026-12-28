## Try every pair

One XOR is a single step for the computer. The trouble is how many of them there are.

The plain way takes every `i` with every `j`, works out `i ^ j`, and adds it to a total. The picture below runs it on the fourth example, with `i` from 3 to 5 and `j` from 1 to 3. The pair is written in binary on the right. Watch the orange places: XOR gives a 1 exactly where the two digits differ.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. But each range can hold 5,000 numbers, which makes 25 million pairs. For ranges of `n` and `m` numbers that is O(n × m) time, with O(1) space. We need the sum without visiting the pairs.

## Count each bit

The total is made of orange digits, each worth the place it stands in: 1, 2, 4 and so on. We added them one pair at a time. We can also add them one place at a time.

One place is easy to count. A pair differs there only when one number has a 1 and the other has a 0. So split each range into its ones and its zeros. Every `i` with a 1 differs from every `j` with a 0, and every `i` with a 0 differs from every `j` with a 1:

`differ = a_ones × c_zeros + a_zeros × c_ones`

Each of those pairs adds the value of the place. The picture below does this on the same nine pairs. Watch the two products match the orange cells at every step. The code never builds the grid; it is there to check against.

<figure data-figure="place-by-place"></figure>

### Counting the ones

We still need the number of ones in a range at one place, and we don't want to walk the range for it. Count up from 0 and look at the 2s place: 0, 0, 1, 1, 0, 0, 1, 1. It repeats in groups of four, two zeros and then two ones. In general a group is `place` zeros and then `place` ones.

So the ones from 0 to `n` come from two parts. Each whole group holds `place` ones. In the numbers left over, the first `place` are zeros and any after that are ones. The picture below counts up to `b`, then takes away the numbers below `a`.

<figure data-figure="count-ones"></figure>

A count that starts at 0 is called a prefix count. Taking one away from another gives the count for a range.

### Why it is correct

Each orange digit belongs to one pair and one place. Adding by places therefore counts every digit once, just as adding by pairs did. Within a place, a differing pair has its 1 either in `i` or in `j`, never both. So the two products share no pair, and together they miss none.

### Two mistakes

Stopping at bit 11 looks safe, because 4096 is close to 5000. But 5000 is larger than 4096, so it has a 1 in the 4096s place, which is bit 12. On `a = b = 4096` and `c = d = 1`, a loop over 12 bits returns 1 instead of 4097. The test `high-bit-only` catches it.

The lower count must stop at `a - 1`. Stopping at `a` throws `a` itself away. With `a = b = 2` and `c = d = 5`, doing that in both ranges returns 0 instead of 7. The test `single-pair-far` catches it.

### Cost

Each place takes a fixed amount of arithmetic, however long the ranges are. The number of places grows with the number of binary digits in the largest bound `M`, so this is O(log M) time. Here that is 13 places. A few numbers are kept, so it is O(1) space.
