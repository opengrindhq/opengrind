## Try every order of the digits

The simplest idea is to write out every arrangement of the digits of `n`, skip any that start with zero, and check whether each one is a power of two. A number is a power of two exactly when it has a single 1 bit, so the check is quick. The idea is correct, but the count of arrangements grows fast. A 9-digit number with no repeated digits has 9! = 362,880 arrangements, and each one has to be built and checked.

Time: O(d! * d) for d digits. Space: O(d).

## Compare digit counts with each power of two (the fast way)

Two numbers are rearrangements of each other exactly when they use the same digits, with the same repeats. So count the digits of `n` once. Then go through the powers of two in turn, `1, 2, 4, 8, ...`, and count the digits of each. The first power whose counts match is a rearrangement of `n`, and the answer is true.

A power of two never starts with zero, so the leading-zero rule never gets in the way. And since `n` has at most ten digits, a power with the same digit count is at most 2^33, so checking up to 2^39 is more than enough.

Walking through `n = 812`: its digits are 8, 1 and 2. The powers go 1, 2, 4, 8, 16, 32, 64, 128. The digits of 128 are 1, 2 and 8, the same as 812, so the answer is true.

Time: a constant number of powers, each with a constant number of digits, so O(1). Space: O(1).
