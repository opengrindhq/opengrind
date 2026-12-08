## Prepend each digit to the answer

Walk both strings from their right ends, as in column addition. Keep a carry. In each column, add the two digits and the carry, and put the last digit of the total in front of the answer. Keep going while either string has digits left or a carry is pending.

This is correct, and at 10,000 digits the copying is quick, so it is fast enough here. But each prepend copies the whole answer built so far. The total copying is O(n^2) time, even though only O(n) space is kept.

## Carry from the right and reverse at the end

The same walk works better if each new digit is added to the end of a list, not the front. The digits then come out from the least significant to the most. Reverse them once at the end.

Take 2718 and 314 as a walkthrough. From the right: 8 + 4 = 12, so write 2 and carry 1. Next, 1 + 1 + 1 = 3, write 3 and carry 0. Next, 7 + 3 = 10, write 0 and carry 1. Next, 2 + 0 + 1 = 3, write 3. The digits written were 2, 3, 0, 3. Reversed, they give 3032.

The carry is at most one, so each column needs only its two digits and that carry. The loop runs once per column, so the time is O(n) and the space is O(n) for the answer. The loop keeps going while a carry is pending, so a carry left after both strings run out still becomes a new leading digit.
