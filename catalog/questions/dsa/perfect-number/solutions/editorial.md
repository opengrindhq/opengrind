## Try every divisor

The definition is easy to check. What's hard is the size: `num` can be 100,000,000, and its divisors could be anywhere below it.

The direct way is to test every number from 1 up to `num - 1`. If it divides `num` with nothing left over, add it to a total. At the end, compare the total with `num`.

The picture below runs this on 6.

<figure data-figure="every-number"></figure>

The total is 1 + 2 + 3 = 6, so 6 is perfect. The method is correct, because no smaller number is skipped.

But there is one test for each number below `num`. That is O(n) time and O(1) space. Near the limit it means about 100 million tests, and nearly all of them find nothing.

## Pairs up to the square root

Look at what one successful test tells us. If 2 divides 16, then 16 ÷ 2 = 8 divides it as well, because 2 × 8 = 16. So divisors come in pairs, and finding one gives us the other for free.

The picture below lists every divisor of 16 over its partner. Watch what happens after the middle.

<figure data-figure="partners"></figure>

The two numbers of a pair can't both be large. If both were above the square root of `num`, their product would be more than `num`. So the smaller one is at most the square root, and we can stop looking there.

The loop tests `d` from 2 while `d × d` is at most `num`. When `d` divides `num`, add `d` and its partner, `num ÷ d`. The picture below runs this on 16. Watch the row close in from both sides.

<figure data-figure="close-in"></figure>

Three tests settle all sixteen numbers. The total is 1 + 2 + 8 + 4 = 15, so 16 is not perfect. Testing small candidates up to the square root like this is called trial division.

### Why nothing is missed

Every divisor above the square root is the partner of one below it. The loop tests all the small ones, so it adds all the large ones too. Three details keep the total right:

- **1 is added before the loop.** Its partner is `num` itself, which must not count. A total that includes `num` returns `false` for 8128, which is perfect.
- **A partner equal to `d` is added once.** For 16, adding 4 twice would give 19, not 15.
- **1 is not perfect.** It has no smaller divisors, so the code returns `false` for it before the total starts at 1.

### Cost

The loop runs about √n times, with a few steps of arithmetic each time. That is O(√n) time. At 100,000,000 it is about 10,000 tests, not 100 million. Only a few numbers are stored, so it is O(1) space.
