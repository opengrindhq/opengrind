You are given two linked lists, `list1` and `list2`. In each list, every value is at least as big as the one before it, so a value can repeat. Either list may be empty.

A value is common when both lists contain it. If it appears `a` times in one list and `b` times in the other, keep it `min(a, b)` times.

Return a new linked list of the kept values: all the odd ones first, then all the even ones. Within each group, values go from smallest to largest.

<figure data-figure="question"></figure>

If the lists share no value, return an empty list. Only the values of the returned list are checked.

## Constraints

- `0 <= list1.length <= 10^5`
- `0 <= list2.length <= 10^5`
- `1 <= value <= 10^9` for every node
- Both lists are sorted in non-decreasing order
