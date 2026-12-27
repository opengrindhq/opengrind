You are given `values`, a list of integers sorted in ascending order, and an integer `k`. Return 1 if `k` is in the list, otherwise 0.

You can't see how long the list is. All you can do is read the value at an index, counting from 0. A read past the end fails.

<figure data-figure="question"></figure>

The tests pass the whole list and check only what you return. So keep to the rule yourself: don't use the length. This is what a failed read looks like:

- **Python:** `values[i]` raises an `IndexError`. A negative index reads from the back, so don't use one.
- **Java:** `values[i]` throws an `ArrayIndexOutOfBoundsException`.
- **C++:** `values.at(i)` throws an `out_of_range` exception. Plain `values[i]` is not checked, so use `at`.
- **JavaScript:** `values[i]` gives `undefined`.

## Constraints

- The list has between 1 and 100,000 values.
- `-10^9 <= values[i] <= 10^9`
- `-10^9 <= k <= 10^9`
- `values` is sorted in ascending order, and a value may appear more than once.
