## Every point in one list

Walk each rectangle and append every integer point it covers to a list. A pick returns a random entry, so every point is equally likely. This is correct, but the list has one entry for every covered point. Two rectangles of 2000 by 2000 points each already hold about 8 million entries, and the rectangles can be far larger than that in total. O(P) time to build and O(P) space, where P is the number of covered points.

## Draw a number, then walk the rectangles

Give each covered point a number from 0 up to the total minus one. Keep each rectangle's size. A pick draws a random number below the total, then walks the rectangles in order, subtracting each size until the number lands inside one. Inside that rectangle, the leftover number gives the point: the width is `x - a + 1`, so the column is `a + r % width` and the row is `b + r // width`. There are at most 100 rectangles, so each walk is short. O(k) per pick, O(k) space.

## Running totals and binary search

The walk in the last approach is the same as a search. Store the running total after each rectangle once, in the constructor. The totals only grow, so the rectangle for a drawn number is the first one whose total is above it, and binary search finds it in O(log k) steps. Then the same division gives the point. O(k) to build, O(log k) per pick, O(k) space.

Take the rectangles `[0, 0, 1, 1]` and `[5, 5, 6, 8]`. They cover 4 and 8 points, so the totals are `[4, 12]`. A draw of 5 is above 4 and below 12, so it lands in the second rectangle with leftover 1. Its width is 2, so the point is `(5 + 1 % 2, 5 + 1 // 2)`, which is `(6, 5)`. A draw of 11 leaves 7 and gives `(6, 8)`, the top right corner.
