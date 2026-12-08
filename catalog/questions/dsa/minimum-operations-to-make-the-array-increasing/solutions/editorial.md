## Walk left to right, raising each element only as far as needed

Each element can only go up. Once an element is fixed, the next one has to beat it. So the cheapest plan is to keep every element as low as allowed.

Walk the array from the left and remember the value the previous element ended on. If the current element is bigger than that value, leave it alone and remember it. If it is not bigger, raise it to one more than that value. The steps are the difference between the new value and the original one. Then remember the raised value as the bar for the next element.

Take nums = [4, 2, 6, 6]:

| Index | Original | Bar from before | Action | Steps | Ends on |
|---|---|---|---|---|---|
| 0 | 4 | none | keep | 0 | 4 |
| 1 | 2 | 4 | raise to 5 | 3 | 5 |
| 2 | 6 | 5 | keep | 0 | 6 |
| 3 | 6 | 6 | raise to 7 | 1 | 7 |

The steps total 4, so the answer is 4.

One pass over the array does constant work per element, so the time is O(n) and the space is O(1).

Why the greedy choice is safe: raising an element by the least possible amount leaves the next bar as low as it can be. A higher raise would only make the next element costlier, so no cheaper total exists.
