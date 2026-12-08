## Sort, then check neighbours

Sort the list. Any two equal values now sit next to each other, and a valid split is simply the sorted list read two at a time. Check that each pair starting at an even index holds equal values. If one does not, the answer is `false`.

Time: O(n log n), dominated by the sort. Space: O(1) beyond the sort.

## Toggle each value in a set

Walk the list with an empty set. The first time a value appears, add it. The next time it appears, remove it. Each pair of equal values cancels out, so after the walk the set holds exactly the values with an odd number of copies. The answer is `true` when that set is empty.

Walk through `nums = [7, 7, 8, 8, 7, 7]`:

- 7: not in the set, add it. Set is {7}.
- 7: in the set, remove it. Set is {}.
- 8: add it. Set is {8}.
- 8: remove it. Set is {}.
- 7: add it. Set is {7}.
- 7: remove it. Set is {}.

The set is empty, so the answer is `true`.

Time: O(n). Space: O(n) for the set, at most one entry per distinct value.
