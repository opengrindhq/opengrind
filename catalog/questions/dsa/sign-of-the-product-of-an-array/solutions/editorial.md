## Multiply everything, then take the sign

Multiply every number in the array together and report the sign of the result: 1 if it is positive, -1 if it is negative, 0 if it is zero. In Python this is exact, because integers never overflow. But the product of 1000 numbers, each up to 100 in size, has about two thousand digits. Multiplying them all is needless work, and in any language with fixed-width integers the running product overflows long before the end. So this is a good check, not the approach to ship.

## Count the negatives and watch for zeros

The sign of a product depends on two things only:

- If any number is zero, the product is zero.
- Otherwise, each negative number flips the sign. An even count of negatives gives a positive product, and an odd count gives a negative one.

So scan the array once. Return 0 at the first zero. Otherwise count the negatives and return -1 if the count is odd, or 1 if it is even.

Walk through `nums = [-2, -2, 7, 9]`. No zero appears. The negatives are -2 and -2, so the count is 2, which is even. The answer is 1. Check: 2 × 2 × 7 × 9 = 252, which is positive.

The scan reads each number once: O(n) time, O(1) space.
