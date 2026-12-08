There are `n` doors in a row, numbered 1 to `n`, and all of them start closed.

There are also `n` people, numbered 1 to `n`. Person 1 goes first, then person 2, and so on up to person `n`. Person `i` toggles every door whose number is a multiple of `i`. To toggle a door means that an open door becomes closed, and a closed door becomes open.

Return a string of length `n`. The character at position j (counting from 1) is '1' if door j is open at the end, and '0' if it is closed.

## Constraints

- `1 <= n <= 10^4`
