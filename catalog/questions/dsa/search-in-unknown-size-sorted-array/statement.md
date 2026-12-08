You are given a list of integers sorted in ascending order. You cannot see how long the list is. You can only read the value at an index. Reading past the end fails: it raises an index error in Python, throws in Java and C++, and gives undefined in JavaScript. The tests hand you the whole list and check only the returned value, so treating the length as unknown is a rule you set yourself: do not use the length. In C++ use `vector::at` to get a failing read, and in Java catch the array index exception.

Given the list `values` and an integer `k`, return 1 if `k` is in the list, otherwise 0.

## Constraints

- The list has between 1 and 100,000 values.
- `-10^9 <= values[i] <= 10^9`
- `-10^9 <= k <= 10^9`
- `values` is sorted in ascending order and may contain duplicates.
