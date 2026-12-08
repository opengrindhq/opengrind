Given a string `s` of lowercase English letters, decide whether it can be cut into two non-empty pieces: a left piece and a right piece that together make up all of `s`, with the left piece first.

A piece is good when at most two different letters appear an odd number of times in it. Letters that appear an even number of times do not count.

Return `true` if some cut gives two good pieces. Otherwise return `false`.

## Constraints

- `2 <= len(s) <= 10^5`
- `s` contains only the letters `a` to `z`
