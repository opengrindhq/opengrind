## Count each value across the lists

A value belongs in the answer when it shows up in every list. Each list holds distinct values, so a value appears at most once per list. That means: if we count how many lists each value appears in, the value is in every list exactly when its count equals the number of lists.

So we keep one counter for each possible value, from 1 to 1000. We read the lists one by one and add one to the counter of each value we see. When every list has been read, we walk the counters in ascending order and keep each value whose counter equals the number of lists. Walking in ascending order gives the sorted answer for free.

Take `[[5, 9, 2, 7], [7, 2, 8], [2, 7, 4, 5, 1]]`, which has 3 lists. After reading everything, the counters for 2 and 7 are both 3, because each of them appears in all three lists. The counter for 5 is 2, since the second list doesn't have it. The counter for 9 is 1. So the answer is `[2, 7]`.

Time is O(S), where S is the total length of the lists, plus a fixed walk over 1000 counters. Space is a fixed table of 1001 counters, so O(1) extra space.

The two-list shortcut is tempting but wrong. Comparing only the first two lists ignores any later list that drops a value.
