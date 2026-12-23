You are given a string `s` of letters and digits. Rearrange it so that all copies of each character sit together in one block. Put the blocks in order of size, with the character that has the most copies first.

<figure data-figure="question"></figure>

Return the rearranged string. It holds every character of `s`, the same number of times.

Uppercase and lowercase letters are different characters: `A` and `a` get a block each.

Characters with the same number of copies can go in either order. If several answers are correct, any one of them is accepted.

## Constraints

- `1 <= s.length <= 5 * 10^5`
- Every character is an uppercase letter (`A` to `Z`), a lowercase letter (`a` to `z`) or a digit (`0` to `9`).
