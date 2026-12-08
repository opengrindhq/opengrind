## Count the set bits of the difference

A bit position counts toward the distance when the two numbers have different digits there. Combine the numbers so that exactly those positions become 1. The exclusive-or (XOR) does this: a bit of the result is 1 when the matching bits of x and y differ, and 0 when they match.

So the answer is the number of 1 bits in `x XOR y`. To count them, use one trick. Subtracting 1 from a number flips its lowest 1 bit to 0 and turns every bit below it to 1. Doing an AND with the original clears that lowest 1 bit. Repeat until nothing is left, counting the steps.

Take x = 5 (101) and y = 3 (011). Their XOR is 110, which is 6:

| Current value | Binary | Clear the lowest 1 | Count |
|---|---|---|---|
| 6 | 110 | 110 AND 101 = 100 | 1 |
| 4 | 100 | 100 AND 011 = 000 | 2 |

The value is now zero, so the answer is 2.

The loop runs once for each differing bit, and a 31-bit number has at most 31 of those. That makes the time constant, O(1), with O(1) space for two integers.
