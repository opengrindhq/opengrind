## Split into revisions and pad

Split both versions on the dots and turn each piece into a number. The shorter list gets zeros added at the end, so both lists have the same length. Then compare the lists from left to right. The first position where they differ decides the answer. Splitting takes O(n) time and the lists take O(n) space.

## Two pointers, one revision at a time

Keep a position in each version. Read the next revision from each, reading digits until the next dot, and turn them into a number as you go. If the two numbers differ, return -1 or 1. If they are equal, move both positions past the dots and read the next pair. A version that has run out reads as zero, so the longer one still decides the answer. This reads each character once, in O(n) time and O(1) space.

Walk through the first example, `3.4.5` and `3.4.5.1`. The first three revisions are 3, 4 and 5 in both, so they are equal. The first version then runs out, so its next revision reads as 0. The second has 1 there. Since 0 is less than 1, the answer is -1.

Comparing the revisions as text would be wrong, because "10" comes before "9" as text, yet 10 is the larger number. Comparing the lists without padding is also wrong, since `[1, 0, 0]` is longer than `[1]` but the two versions are equal.
