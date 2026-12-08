## Three lists joined

Walk the list once. Each value goes into one of three lists: smaller than the pivot, equal to it, or larger. Values are appended in the order you meet them, so each list keeps its original order. At the end, join the lists in the order smaller, equal, larger.

Every value is handled once, so the time is O(n). The three lists together hold every value, so the extra space is O(n).

An in-place swap looks tempting, because it avoids the extra lists. But a swap moves a value past others of its own kind, so the order inside the smaller and larger groups breaks. Appending keeps the order for free.

Take `nums = [6, 2, 9, 4, 1, 6, 8]` with `pivot = 6`:

| Value | Compared with 6 | Lists after this value (smaller / equal / larger) |
|---|---|---|
| 6 | equal | [] / [6] / [] |
| 2 | smaller | [2] / [6] / [] |
| 9 | larger | [2] / [6] / [9] |
| 4 | smaller | [2, 4] / [6] / [9] |
| 1 | smaller | [2, 4, 1] / [6] / [9] |
| 6 | equal | [2, 4, 1] / [6, 6] / [9] |
| 8 | larger | [2, 4, 1] / [6, 6] / [9, 8] |

Join the lists: `[2, 4, 1, 6, 6, 9, 8]`.
