## Count the copies, then pair from the smallest value

If the list has an odd length, it cannot be a doubled list, so the answer is empty. Otherwise, count how many copies each value has.

Walk through the distinct values from smallest to largest. When you reach a value with copies left, those copies cannot be doubles of anything: every smaller value has already been matched. So they must be originals. Each one needs a partner copy of its double. Take those partners away, and record the value once per copy.

Zero is the one value that doubles to itself, so its copies pair up with each other. An odd count of zeros means no answer.

If at any point the double has too few copies, the list is not doubled, and the answer is empty.

Take example 1, `[5, 10, 2, 4, 2, 1]`. The counts are 1:1, 2:2, 4:1, 5:1, 10:1. The value 1 needs one 2, and there are two, so one 2 is left. The value 2 now needs one 4, and there is one. The value 4 has none left. The value 5 needs a 10, and there is one. The originals are 1, 2 and 5.

Each distinct value is handled once, and the values are sorted first, so the time is O(n log n). The counts take O(n) space.
