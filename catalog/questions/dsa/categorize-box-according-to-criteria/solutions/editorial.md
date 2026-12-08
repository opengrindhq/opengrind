## Check bulky and heavy separately

Answer two yes-or-no questions, then map the answers to a label.

Is the box bulky? It is if any side is 10000 or more, or if the volume is one billion or more. The volume is the three sides multiplied together. Is the box heavy? It is if the mass is 100 or more.

Then the four labels are the four combinations of those two answers. Bulky and heavy give Both. Bulky alone gives Bulky. Heavy alone gives Heavy. Neither gives Neither.

Walk through example 3, with sides 1500, 1500 and 1000 and mass 100. No side reaches 10000. The volume is 1500 times 1500 times 1000, which is 2250000000. That is at least one billion, so the box is bulky. The mass is exactly 100, which counts as heavy. The answer is Both.

The volume can be as large as 10^15 with the limits given. That does not fit in a 32-bit integer, so use a 64-bit integer for the product in languages that have fixed-width integers. Python handles large integers itself.

Each box needs a fixed number of comparisons, so the time is O(1) and the space is O(1).

Two details trip people up. A threshold of 100 or 10000 or one billion counts as reaching it, so the comparison is greater-or-equal. And a single long side makes a box bulky even when its volume is small.
