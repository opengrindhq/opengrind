You are given two strings, `s` and `t`. Find the shortest piece of `s` that holds every letter of `t`. A piece is a run of neighbouring letters.

<figure data-figure="question"></figure>

- Letters may repeat. If `t` has a letter twice, the piece needs it at least twice.
- The letters can be in any order, with other letters between them.
- Upper and lower case are different letters: `a` is not `A`.

Return the piece. If several are equally short, return the one that starts first. If there is none, return the empty string.

## Constraints

- `1 <= s.length, t.length <= 10^5`, and `t` may be longer than `s`.
- `s` and `t` contain only English letters, upper or lower case.
