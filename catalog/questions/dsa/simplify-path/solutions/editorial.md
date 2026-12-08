## Copy the list of names on every step

Split the path at its slashes and walk the parts in order. Keep a list of the names kept so far. An ordinary name makes a new list with that name added to the end. A double dot makes a new list without its last name. Skip empty parts and single dots. At the end, join the names with slashes and put a slash in front.

The rules are simple, and every step is correct. But each step copies the whole list, so a long path with many names does a lot of copying. The work grows with the square of the path length. At 3,000 characters that still passes every test.

## Split the path and use a stack

The same walk works with one stack changed in place. A double dot always undoes the most recent name kept, and the most recent name is the top of the stack. So a double dot pops the stack, and an ordinary name is pushed. A double dot on an empty stack is at the root, and nothing happens.

On `/a/./b/../../c/`, the parts are `a`, `.`, `b`, `..`, `..`, `c`, and an empty part at the end:

| Part | Action | Stack |
|---|---|---|
| `a` | push | `a` |
| `.` | skip | `a` |
| `b` | push | `a, b` |
| `..` | pop | `a` |
| `..` | pop | (empty) |
| `c` | push | `c` |
| empty | skip | `c` |

The answer is `/c`. Each part is handled once, so the time is O(n) and the space is O(n) in the worst case.
