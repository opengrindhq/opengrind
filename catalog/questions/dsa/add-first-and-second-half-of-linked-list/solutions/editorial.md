## Split, then add from the end

The list has `n` nodes. The first half is the first `(n + 1) / 2` nodes, so the middle node of an odd list belongs to the first half. The second half is everything after it. Each half is a whole number, with its head as the most significant digit.

Adding two numbers is easiest from the last digit. Start at the last digit of each half and move toward the front, adding both digits and any carry. Write the ones digit of each total, pass the tens digit on as the carry, and keep going while either half has digits or a carry is left.

When the loop ends, the digits you wrote are in reverse order. Drop zeros at the most significant end, but keep one 0 if the whole sum is 0. Then build the new list from the front, so the most significant digit ends up at the head. An empty list gives a single 0.

On the first example, `[4, 0, 7, 1, 8]`, the first half is 4, 0, 7 (407) and the second is 1, 8 (18):

- Units: 7 + 8 = 15. Write 5, carry 1.
- Tens: 0 + 1 + 1 = 2. Write 2, carry 0.
- Hundreds: 4. Write 4.

The digits written are 5, 2, 4. Read in reverse, the answer is 425.

Time is O(n), since every node is read once and each digit is written once. Space is O(n) for the array of digits and the output digits. Using less extra space would mean reversing the second half in place, so that both halves can be read from their last digits.
