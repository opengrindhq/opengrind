## Walk up through the numbers that keep x's bits

Every element of the array has to keep all the bits that `x` has set, or the AND would lose them. The first element can be `x` itself, which is the smallest such number. Then, for each next element, count upwards and take the first number that still contains every bit of `x`. Taking the smallest valid number at each step gives the smallest last element.

The idea is correct, but it counts one integer at a time. With `x = 1` and `n = 10^8`, every odd number is a candidate, so the walk looks at about 2 × 10^8 integers. With `x = 67108863`, the next valid number is about 6.7 × 10^7 above the last one, so the answer alone is far too large to reach by counting.

Time: O(answer), since every integer up to the answer gets looked at. Space: O(1).

## Place the bits of n - 1 into the zero bits of x (the fast way)

The walk above picks the same numbers as a simple rule. Write `n - 1` in binary. The array's extra elements can be `x` with some of its zero bits switched on. So go through the bits of `x` from the lowest up. When a bit of `x` is zero, it takes the next bit of `n - 1`, lowest first. When a bit of `x` is one, skip it. The answer is `x` with the switched-on bits.

Walking through `n = 3`, `x = 6` (binary 110): `n - 1 = 2`, which is binary 10. Bit 0 of `x` is zero and takes bit 0 of 2, which is 0, so nothing changes. Bits 1 and 2 of `x` are one, so they are skipped. Bit 3 of `x` is zero and takes bit 1 of 2, which is 1, so bit 3 is switched on. The answer is 6 + 8 = 14, matching the array 6, 7, 14.

Time: O(log answer), one step per bit. Space: O(1). The result can need more than 32 bits, so the answer is stored in a 64-bit value.
