## Raise the error, catch it at the edge

Write the checker the way a test library would. `to_be` raises an error with the message "Not Equal" when the values differ, and returns true otherwise. `not_to_be` raises "Equal" when they match. A thin outer class calls each check, catches the error and hands back its message, or `"true"` when nothing was raised.

It is correct because each check raises exactly when it fails, with its own message, and the outer layer turns that into the reply the tests read. Catch only the error the check raises, so a real bug is not reported as a failed check.

Each call is one comparison: `O(1)` time per call and `O(1)` space.

## Hold the value, compare strictly

The constructor stores `val`. `to_be(other)` returns `"true"` when `other` equals the stored value, and `"Not Equal"` otherwise. `not_to_be(other)` returns `"true"` when they differ, and `"Equal"` otherwise. No call changes the stored value, so every call is judged on its own.

It is correct because the two methods test opposite conditions, and each failure message says what was found: `to_be` fails on different values, `not_to_be` fails on equal ones. Compare the values themselves. In Python, `is` compares object identity, and two equal large integers can be different objects.

`O(1)` time per call and `O(1)` space.

## Walkthrough of Example 1

The checker holds 7.

| Call | Check | Result |
|---|---|---|
| `to_be(7)` | 7 equals 7, the check holds | `"true"` |
| `to_be(3)` | 7 differs from 3, the check fails | `"Not Equal"` |
| `not_to_be(3)` | 7 differs from 3, the check holds | `"true"` |
| `not_to_be(7)` | 7 equals 7, the check fails | `"Equal"` |

The stored 7 never changes, so the same value is used in all four calls.
