There are `n` doors in a row, numbered 1 to `n`. All of them start closed.

There are also `n` people, numbered 1 to `n`. They go one at a time, in order. Person `i` toggles every door whose number is a multiple of `i`: a closed door opens, and an open door closes. So person 1 toggles every door, person 2 toggles every second door, and person `n` toggles only door `n`.

<figure data-figure="question"></figure>

Return a string of length `n` that shows the doors after everyone has gone. Its first character is for door 1, its second for door 2, and so on. Each character is `'1'` if that door is open and `'0'` if it is closed.

## Constraints

- `1 <= n <= 10^4`
