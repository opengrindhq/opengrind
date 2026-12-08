## Count both halves at every cut

Try each cut in turn. For the left part and the right part, count the values and find each side's dominant value, if it has one. The first cut where both sides have one, and they are the same value, is the answer. Return -1 if no cut passes.

Counting a side means reading it fully, so each cut costs O(n) work and the whole search is O(n²) time. The space is O(n) for the counts. This is correct, and it is the right idea to explain first. It is too slow for 100,000 places.

## Find the dominant value once, then sweep the cut

Both halves must have the same dominant value. If a value dominates both halves, its count in the two halves adds up to more than half of the whole list. So that value dominates the whole list too. The list has only one such value, so call it x.

Count the whole list once to find x and how many times it appears, which is total. Then move the cut from left to right. Keep `left`, the number of x's up to the cut. The right side has `total - left` of them. At each cut, x must be more than half of the left side and more than half of the right side. Return the first cut that passes.

Each step moves the cut by one place, so the sweep is O(n) time and O(n) space for the counts.

Walk through `[4, 8, 8, 8, 3, 8]`. Here x is 8, and total is 4. After place 0, left is 0 and the cut fails. After place 1, left is 1 of 2 places, which is not more than half. After place 2, left is 2 of 3 places, and the right part has 4 - 2 = 2 eights in 3 places. Both pass, so the answer is 2.
