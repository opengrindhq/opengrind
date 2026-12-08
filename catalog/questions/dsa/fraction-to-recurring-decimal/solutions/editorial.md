## Scan a list of leftovers

Write the division out by hand. Take the whole part first. Then, for each new digit, multiply what is left over by ten, divide by the denominator, and the quotient is the digit. What is left over after that is the next amount to divide.

The digits after the point depend only on that amount left over. So once an amount comes back, every digit from its first place on repeats. Keep a list of the amounts seen so far. Before each digit, look for the current amount in the list. If it is there, put the parentheses at its position.

Stop when nothing is left over. Then there is no repeat, and the digits are written as they are.

The list is searched once per digit, so the time is O(L²) for an answer of length L. That is fine here, because the answer is at most 10,000 characters.

## Keep a map of leftovers

The same walk works with a map from each amount left over to the place of its digit. Looking up a key takes about one step, so each digit costs constant time. The time is O(L), and the space is O(L) for the map and the digits.

Handle the signs first. The result is negative when exactly one input is negative. Then work with the absolute values, and remember that the absolute value of the smallest 32-bit number does not fit in 32 bits, so use a wider type.

Take 22 over 7 from the third example. The whole part is 3, and 1 is left over. The digits are 1, 4, 2, 8, 5, 7. After the 7, the amount left over is 1 again, the same as before the first digit. So the block 142857 repeats from its first place: 3.(142857).

Each approach reads each digit once, and the map approach does constant work for each one.
