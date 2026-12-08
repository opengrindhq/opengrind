A waiting room starts empty. You are given a string `s` with one character per second. For each second:

- `'E'` means a person enters the room and takes a chair.
- `'L'` means a person leaves the room and frees their chair.

Return the fewest chairs the room needs so that every person who enters finds a free chair when they arrive.

## Constraints

- `1 <= s.length <= 50`
- `s` contains only `'E'` and `'L'`.
- `s` is valid: nobody leaves when the room is empty.
