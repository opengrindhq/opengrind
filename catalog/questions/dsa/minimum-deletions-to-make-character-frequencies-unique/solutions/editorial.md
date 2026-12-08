## Largest count first, with a set of taken counts

Only the counts matter, not the letters. Count how often each letter appears, then look at that list of numbers. Two letters clash when they share a count, and the fix is always to lower one of them.

Walk the counts from largest to smallest. Keep a set of the counts already taken. For each count, if it is in the set, lower it by one and add one deletion. Repeat until it is free or it reaches zero. A count of zero means the letter is gone, so it takes no part in the clash. Then add the count to the set.

Starting with the biggest counts works because a count that is already taken never has to move. The letters that come later are smaller, so they have room below them.

Take `s = "ppppqqqqrr"`. The counts are p 4, q 4, r 2. Sorted from largest, that is 4, 4, 2. The first 4 is taken. The second 4 clashes, so it drops to 3 with one deletion. The 2 is free. The total is 1.

The counts are read once, then the sorted list has at most 26 numbers. Time is O(n) for the counting, and the rest is constant work. Space is O(1) beyond the 26 letter counts.

Lowering a count only as far as it needs to go is the cheapest choice for that letter. Dropping it further would waste deletions for nothing.
