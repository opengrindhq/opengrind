## Check every part from scratch

For every start and end, take the part between them and test every pair of its values for a shared bit. Keep the longest part that passes. The test is correct, but it repeats the same comparisons over and over, and there are about 5 billion parts to test for 100,000 values. Testing one part can take time quadratic in its length, so the total is O(n⁴) time in the worst case, which is too slow at these limits.

## Slide a window and keep the bits used so far

Walk the array once from left to right, keeping a window that is always pleasant. Keep one number, `used`, that holds the OR of every bit used by the window.

When a new value `x` arrives, check `used & x`. If it is zero, the window grows: add `x` to `used` and extend the window. If it is not zero, `x` clashes with something in the window. Remove the leftmost value and take its bits out of `used`, then check again, and repeat until `x` fits.

Taking a value out with XOR works because the values in a pleasant window share no bits. Their bits do not overlap, so XOR clears exactly the bits that value contributed. Each value enters and leaves the window once, so the total is O(n) time and O(1) extra space.

Walk-through on `nums = [6, 1, 8, 4, 2, 10]`. The window grows to 6, 1, 8 with `used = 15`. The value 4 clashes, so 6 leaves and the window is 1, 8, 4. The value 2 fits, giving the window 1, 8, 4, 2 of length 4. The value 10 clashes with 8 and 2, so 1, 8, 4, 2 shrink step by step until 10 fits alone. The longest window seen is 4.
