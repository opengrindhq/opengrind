You are given `lists`, an array of `k` linked lists of integers. Each list is sorted from smallest to largest, and a value can repeat, in one list or across lists.

Merge them into one linked list, sorted the same way, and return it. Keep every copy of a repeated value.

<figure data-figure="question"></figure>

Any of the lists can be empty, and so can `lists` itself. If there are no values at all, return an empty list.

## Constraints

- `0 <= k <= 10^4`
- `0 <= lists[i].length <= 500`
- `-10^4 <= lists[i][j] <= 10^4`
- The lists hold at most `10^4` values in total
