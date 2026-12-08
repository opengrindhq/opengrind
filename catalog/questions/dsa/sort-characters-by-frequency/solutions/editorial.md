## Recount the rest of the string for every block

Find the character with the most copies in what is left. Write all of its copies, remove them from the string, and repeat with what remains. Each round writes one whole block, and the rounds come out in order of size, so the answer is right.

The extra work is the cost. Every round scans the whole remaining string to count it, and there can be up to 62 distinct characters. So the time is O(k × n), where k is the number of distinct characters and n the length. At the limits that is at most 62 rescans of 500,000 characters, about 31 million steps, which is far more work than the approach below.

## Count once, then sort the counts

Count how many copies each character has, in one pass. Sort the distinct characters by that count, most copies first. Then write each character out as many times as it was counted.

Take the string `x9x9y`. The counts are x: 2, 9: 2, and y: 1. Sorting by count puts x and 9 first, since both have two copies, and y last with one. Writing each block out gives `xx99y`. The answer `99xxy` is also right, because x and 9 tie.

Counting takes one pass over the string. Sorting the distinct characters takes at most 62 steps, since there are only 62 letters and digits. The total time is O(n), and the space is O(n) for the output and the counts.
