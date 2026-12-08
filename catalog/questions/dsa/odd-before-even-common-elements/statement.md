You are given two linked lists. Each one holds its values in non-decreasing order, and either list may be empty.

A value is common when both lists contain it. If a value appears `a` times in the first list and `b` times in the second, it is kept `min(a, b)` times.

Return a new linked list of the kept values. Put every odd value first and every even value after them. Inside each group, keep the values in the order they come in the lists, so each group stays in non-decreasing order.

The tests check only the values of the returned list.

## Constraints

- `0 <= list1.length <= 10^5`
- `0 <= list2.length <= 10^5`
- `1 <= value <= 10^9` for every node
- Both lists are sorted in non-decreasing order
