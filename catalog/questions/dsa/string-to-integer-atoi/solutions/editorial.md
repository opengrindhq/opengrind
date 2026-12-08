## Collect the digits, then convert

Skip the leading spaces, then read one optional sign. Gather the digit characters that follow into a list. If the list is empty, the answer is 0. Otherwise join the digits into one number, apply the sign, and clamp the result to the 32-bit range.

Python holds integers of any size, so this is correct here. A fixed-width language would overflow while the digits are still being read, which is why the next approach caps as it goes. Time is O(n) and space is O(n) for the digit list.

## Cap the value while reading

Do the same skipping and sign reading. Then read digits one at a time into a running value. After each digit, cap the value at 2^31. Once the value passes the limit, the answer is settled, and the capped value gives the same clamped result as the exact number would. Apply the sign and clamp at the end. Time is O(n) and space is O(1).

Walk through `"  -2300 items"` with this approach. Two spaces are skipped. The `-` sets the sign to negative. The digits 2, 3, 0 and 0 give the running values 2, 23, 230 and 2300. The space after them stops the read. The sign times the value is -2300, which is inside the range, so the answer is -2300.

A longer input shows the cap. For `"99999999999"` the running value reaches 2147483648 after ten digits and stays there. The clamp then returns 2147483647.
