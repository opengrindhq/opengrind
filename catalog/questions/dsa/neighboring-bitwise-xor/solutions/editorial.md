## Try every original array

Every original is a list of bits, so there are 2 to the power n of them. For each one, build its derived array with the ring rule, where the last entry pairs the last bit with the first. If one matches the given array, the answer is true. Otherwise it is false.

This is correct, but it is only practical for short arrays. Each extra entry doubles the work. For 100,000 entries it can never finish. O(n · 2^n) time, O(n) space.

## XOR every entry of derived

Each bit of the original appears in exactly two entries of derived: once with its left neighbour and once with its right. Two copies of the same bit cancel under XOR. So the XOR of all the entries of derived is always 0 for a valid array.

The converse holds too. When the total is 0, you can build an original by starting the first bit at 0 and following the chain. The closing entry then matches. So the check is one pass that XORs every value and asks whether the total is 0.

On the first example, `derived = [1, 0, 0, 1]`, the running total goes 1, then 1 XOR 0 = 1, then 1 XOR 0 = 1, then 1 XOR 1 = 0. The total is 0, so the answer is true. Starting from 0, the chain gives `[0, 1, 1, 1]`.

O(n) time and O(1) space.
