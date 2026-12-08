## Compare each entry with the whole list

Take one entry. Scan the whole list for a strictly smaller value, then scan again for a strictly greater value. If both scans find something, count the entry. Do this for every entry.

This is correct because the question only asks whether some smaller value and some greater value exist anywhere in the list. It costs a full scan per entry, so O(n²) time and O(1) space.

## Find the extremes, then count what sits between them

Find the lowest value `lowest` and the highest value `highest`. An entry has a smaller value somewhere in the list exactly when it is above `lowest`. It has a greater value exactly when it is below `highest`. So the entry counts when `lowest < x < highest`.

Copies of the extremes fail that test, which is right: a copy of the lowest value has nothing smaller anywhere in the list.

Walk through `[4, 4, 9, 1, 6]`. The lowest value is 1 and the highest is 9. The two 4s are above 1 and below 9, so both count. The 9 is not below 9, and the 1 is not above 1. The 6 is between them, so it counts. The answer is 3.

Finding the extremes takes one pass, and counting takes one more: O(n) time, O(1) space.
