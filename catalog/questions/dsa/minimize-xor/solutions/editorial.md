## Adjust set bits from num1

If `x` could be any number, we would return `num1` and get an XOR of 0. But `x` must have as many set bits as `num2`, and that may be more or fewer than `num1` has.

The brute force goes through every `x`, skips those with the wrong number of set bits, and keeps the smallest XOR. No number here needs more than 30 bits, but that is still about a billion values.

Most of that work is wasted, because each position can be judged alone. XOR gives 0 where two bits are equal and 1 where they differ. So a set bit of `x` does one of two things:

- Where `num1` has a 1, it is a match. The XOR goes down by what the position is worth.
- Where `num1` has a 0, it is extra. The XOR goes up by what the position is worth.

The picture below tries all four positions for a single set bit when `num1` is 12.

<figure data-figure="choices"></figure>

So we want as many matches as we can get, in the highest positions. Extra set bits go in the lowest.

The first way to do that starts with `x = num1`, where every set bit is a match. If `x` has too many set bits, give up the lowest matches: clear the lowest set bit until the number is right. The picture below does this for 29, when `x` may keep only one.

<figure data-figure="adjust"></figure>

If `x` has too few, add set bits instead, each in the lowest position where `x` has a 0. If the numbers of set bits are equal, neither loop runs and the answer is `num1`.

### Cost

At most 30 set bits are cleared or added, and each one added scans at most 32 positions. That limit never grows, so time and space are both O(1).

## Greedy bit placement

We can also build `x` from 0 and never clear anything. Pass one reads `num1` from the left and matches its set bits while `x` still needs some. Pass two puts whatever is left in the lowest positions where `x` has a 0. Watch the XOR fall in pass one and rise in pass two.

<figure data-figure="place"></figure>

### Why it never misses

A position changes the XOR by the same amount whatever the other positions hold. So the best choice is the set bits that take the most off, then those that add the least. Pass one takes the first kind in order, and pass two the second. Swapping any chosen position for one we passed over can only make the XOR bigger.

### Near misses

Matching from the right gives up the wrong 1s. On `msb-priority-trap`, where `num1` is 12 and `x` gets one set bit, it returns 4 with an XOR of 8. The answer is 8, with an XOR of 4.

Putting extra set bits high is the other slip. The picture below runs it on `extra-bits-placement-trap`.

<figure data-figure="fill-high"></figure>

Extra set bits may also have to go above the top set bit of `num1`. On `value-limits-one`, `num1` is 1 and `x` needs 13 set bits, so the answer is 8191, or thirteen 1s in a row. That is why pass two checks 32 positions, not only those `num1` uses.

### Cost

Two passes over 32 positions make 64 looks, whatever the input. Time is O(1) and space is O(1).

This is no faster in O terms than adjusting `num1`. What it saves is starting the scan again for every extra set bit.
