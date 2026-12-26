## Walk up to the last element

The AND keeps a one only when every element has it. So every element must have all the ones of `x`, and it may have others too.

That tells us how to build the array. Start at `x` itself, the smallest number with those ones. Then count up, and each time take the first number that still has them all. The picture below does this for `n = 3` and `x = 6`. Watch how many numbers it throws away.

<figure data-figure="walk"></figure>

This is a greedy method, and it is correct. Each element is the smallest number that fits after the one before it, so no other array can be lower at any position. The AND is exactly `x`, because `x` is in the array and every other element has its ones.

The cost is one check for each number between `x` and the answer, O(answer - x) time and O(1) space. With `n = 10^8` and `x = 1`, that is about 200 million checks. With the same `n` and `x = 67108863`, the answer passes 6 × 10^15, and counting never gets there.

## Jump straight to the last element

The walk throws numbers away because it changes places it must not touch. So leave the ones of `x` alone, and look only at the free places, where `x` has a 0. The picture below keeps just the numbers that fit. Read the blue digits from row to row.

<figure data-figure="elements"></figure>

**The free places count 0, 1, 2 and so on.** The first element has count 0, so the last of `n` elements has count `n - 1`. Write `n - 1` in binary, put its digits in the free places, and we have the last element without visiting the others. This is bit manipulation: we build the number one binary digit at a time.

None is missed. Every mix of digits in the free places gives a number that fits. The ones of `x` add the same amount to every row, so counting up in the free places also goes up in value.

The picture below does this for the same example. It visits the places from the right, the lowest first.

<figure data-figure="jump"></figure>

When no digits remain, we can stop: every place further left keeps the digit `x` has there.

### Two near misses

Adding `n - 1` to `x` forgets the ones that must stay. For `n = 2` and `x = 5` it gives 6, or `110`. The lowest one of 5, `101`, is lost. The answer is 7.

The other slip keeps the ones but puts every digit to the left of them. The picture below tries it with `n = 3` and `x = 5`.

<figure data-figure="wrong-places"></figure>

### Cost

Each pass visits one place, and we stop after the last digit of `n - 1` is used. The answer has at most 53 binary digits, so there are at most 53 passes. That is O(log answer) time and O(1) space. When `n` is 1 there is nothing to put in, and the answer is `x`.

The answer can need more than 32 bits. In C++ and Java, use a 64-bit `result`, and shift a 64-bit 1. In JavaScript, shifts work on 32 bits only, so the code uses powers of 2 and division.
