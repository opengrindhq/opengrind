## Count the copies of each value

Each half can hold at most one copy of any value. So the question is about how many copies of each value there are.

A value with three or more copies cannot fit. Two halves can hold at most two copies of it, one each, and the third copy has nowhere to go.

A value with one or two copies always fits. Give one copy to each half. Any values left over, with one copy each, can be shared out so that both halves end up the same size. The list has even length, so this always balances.

So the method is: count how often each value appears. If none appears more than twice, the answer is true. Otherwise it is false. You can stop as soon as a value reaches three.

Walk through the first example, `nums = [1, 2, 2, 3, 4, 5]`.

| Value | Copies |
|---|---|
| 1 | 1 |
| 2 | 2 |
| 3 | 1 |
| 4 | 1 |
| 5 | 1 |

No value has more than two copies, so the answer is true. One split is `[1, 2, 3]` and `[2, 4, 5]`.

Complexity: one pass over the list gives O(n) time. The counts take O(n) space in the worst case.
