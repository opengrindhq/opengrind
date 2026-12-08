## Count, multiply, then divide

The share of matching characters is the count divided by the length. The answer needs that share as a whole percentage, rounded down, so the work is:

1. Count the characters equal to the letter.
2. Multiply the count by 100.
3. Divide by the length using whole-number division, which drops whatever is left over.

Multiplying first matters. Dividing first would turn every share below 100 percent into 0, because the fraction is lost before the scaling happens. Multiplying first keeps the fraction until the last step.

Take `mississippi` with the letter `s`. The letter appears 4 times, and the string has 11 characters. Then 4 times 100 is 400, and 400 divided by 11 is 36 with a remainder, so the answer is 36. The exact share is 36.36 percent, which rounds down to 36.

A decimal division can also go wrong. Dividing 29 by 50 and multiplying by 100 should give exactly 58, but in binary floating point it can come out as 57.99999 and cut down to 57. Staying in whole numbers avoids this.

The scan reads each character once and keeps one counter, so the time is O(n) and the extra space is O(1), where n is the length of the string.
