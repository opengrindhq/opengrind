## Check every pair of events

Try every ordered pair of events. The pair is allowed when the first one ends before the second starts, and then their values can be added. Also keep the best single event, because attending one event on its own may be the best answer.

With 100,000 events there are about 10 billion ordered pairs, so this is correct but far too slow at that size. The time is O(n²), and the space is O(1).

## Sort by start, then look up the next event

Sort the events by start time. Compute `best[i]`, the largest value among events i and later in the sorted list. For each event, every event that can come after it starts after its end time. Because the list is sorted by start, those events form one tail of the list, beginning at the first event that starts strictly after this one ends. Find that position with a binary search, and pair this event with `best` from that position.

Walk through example 1, with events `[1, 3, 4]`, `[3, 5, 5]` and `[6, 8, 2]`. They are already in start order. Their tail maxima are 5, 5 and 2.

- The event `[1, 3]` with value 4: the first start after time 3 is the third event, and its tail maximum is 2. Total 6.
- The event `[3, 5]` with value 5: the first start after time 5 is again the third event. Total 5 + 2 = 7.
- The event `[6, 8]` with value 2: nothing starts after time 8, so only its own value counts. Total 2.

The best single event is 5, so the answer is 7.

Sorting takes O(n log n) time. Each event then does one binary search, O(log n). The total is O(n log n) time and O(n) space.
