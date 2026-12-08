## Count the elements that aren't multiples

Look at each element on its own. Divide it by 3 and look at the remainder.

- A remainder of 0 means the element is already a multiple of 3. It costs nothing.
- A remainder of 1 means it is one above a multiple. One move down fixes it.
- A remainder of 2 means it is one below a multiple. One move up fixes it.

So every element that isn't already a multiple costs exactly one move, whichever way it goes. Each move changes one element, so no element can be fixed by fewer moves than it needs, and the total is the number of elements that aren't multiples.

Add one for each element whose remainder is not 0. This is O(n) time, where n is the number of elements, and O(1) extra space.

Charging each element its remainder is wrong. That counts a move down only, and a remainder of 2 would cost two, when one move up is enough.

## Walk through an example

Take `nums = [5, 9, 8, 6]`.

| Element | Remainder mod 3 | Moves needed |
|---|---|---|
| 5 | 2 | 1 (up to 6) |
| 9 | 0 | 0 |
| 8 | 2 | 1 (up to 9) |
| 6 | 0 | 0 |

The total is 2, so the answer is `2`.
