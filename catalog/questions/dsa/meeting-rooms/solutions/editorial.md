## Compare every pair

Take every two meetings and check whether they overlap. Two meetings overlap when each one starts before the other one ends. If any pair does, the answer is `false`. If none does, it is `true`.

This is correct, but with 10,000 meetings there are about 50 million pairs, so it is slow. Time is O(n^2), space is O(1).

## Sort by start, then check neighbours

Put the meetings in order of their start times. Walk the sorted list once. Each meeting must start at or after the previous meeting ends. If it starts before that, the two clash and the answer is `false`.

Why neighbours are enough: after sorting, if any two meetings overlap, some meeting before the later one must still be running when it starts. The one just before it in the sorted order is the latest to start, so checking that pair catches the clash. Time is O(n log n) for the sort. Space is O(log n) for the sort's own working memory.

Walkthrough with example 3, `[[4, 6], [1, 3], [6, 8]]`. Sorted, the list is `[1, 3], [4, 6], [6, 8]`. The second meeting starts at 4, which is not before 3, so it is fine. The third starts at 6, which is not before 6, so it is also fine. The answer is `true`. The 6 to 8 meeting starts exactly when 4 to 6 ends, and that is allowed.
