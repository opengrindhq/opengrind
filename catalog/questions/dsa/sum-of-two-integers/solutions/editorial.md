## Repeat XOR and carry until none is left

Adding two binary numbers has two parts at every bit position. The sum of the two bits, ignoring any carry, is their XOR: 1 and 0 give 1, while 1 and 1 give 0. The carry is their AND, and it moves one place to the left. The total is the XOR result plus the carries. The carries form a new pair of numbers, so the same step applies again. Repeat with the new pair until the carries are all zero.

Walk through 5 and 9, which are 0101 and 1001 in binary.

- Round 1: XOR gives 1100, which is 12. AND gives 0001, and shifting it left gives 0010, which is 2. The new pair is 12 and 2.
- Round 2: 12 is 1100 and 2 is 0010. They share no 1 bits, so the carry is 0. XOR gives 1110, which is 14.

The carries are zero, so the answer is 14.

Each round moves the carries one place left. With 32-bit values, a carry must leave the top bit within 32 rounds, so the loop runs O(w) times, where w is the bit width. Here that is a constant, so the time is O(1), and the space is O(1).

Python integers never overflow, so a negative input would keep the carry alive forever. The Python code keeps only the low 32 bits during the loop. At the end it reads a result with the top bit set as a negative number. Other languages wrap around at 32 bits on their own.
