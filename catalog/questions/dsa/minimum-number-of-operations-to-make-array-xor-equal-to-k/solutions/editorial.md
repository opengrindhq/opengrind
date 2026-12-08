## Check the parity of each bit

Go through the bit positions one at a time. For a position, count how many elements have that bit set. The XOR of the array has that bit set exactly when the count is odd. If that parity differs from the same bit of k, one flip on any element settles the position. Add one for each such position.

Values are at most 10^6, so 20 bit positions cover them all. Time is O(20 n), space is O(1).

## XOR everything with k and count the set bits

Start from k and XOR in every element. What remains, call it d, shows the positions where the array and the target disagree. Flipping one bit of one element changes exactly one bit of the array's XOR, and it can be any bit we choose. So each set bit of d needs one flip, and no flip can settle two of them. The answer is the number of set bits in d.

Take the first example, `nums = [7, 2, 5]` with k = 4. Start from 4. XOR in 7 to get 3, XOR in 2 to get 1, and XOR in 5 to get 4. The result 4 has one set bit, so the answer is 1. The array itself XORs to 0, and 0 differs from 4 in exactly one bit, the one worth 4.

Time is O(n) for the XOR and O(1) for counting the bits of a number under 2^20. Space is O(1).
