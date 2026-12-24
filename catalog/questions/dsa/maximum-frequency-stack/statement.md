Build a stack-like structure whose `pop` removes the value that appears most often, not always the one on top.

Write a class `FreqStack`. Its constructor takes no arguments and makes an empty structure. It has two methods:

- `push(val)` puts the integer `val` on top. The same value may be pushed many times, and each push adds one more copy.
- `pop()` finds the value with the most copies in the structure now, removes its copy nearest the top, and returns it. If several values tie for the most copies, it picks the one whose newest copy is nearest the top.

<figure data-figure="question"></figure>

## Constraints

- `0 <= val <= 10^9`
- At most `2 * 10^4` calls will be made to `push` and `pop` in total.
- `pop` is only called when the structure holds at least one value.
