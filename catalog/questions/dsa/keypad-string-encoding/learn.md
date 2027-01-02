## Pattern

One pass with a small memory: work out the fixed facts first in a lookup table, then walk the string and remember only what the next step needs.

## Key insight

Whether a `#` is needed depends on two keys: this letter's, and the one of the last letter typed. A space is not a letter, so it never changes what we remember.

## Questions that lead there

1. Show `question`. How would you type the `c` on this phone? Which key, and how many presses?
2. Type `a` and then `b` with nothing between them. Which other letter looks the same?
3. When do two neighbouring letters need a `#`, and when does the digit already show the change?
4. Does the key for `c` ever depend on the string? So when could you work it out?
5. Show `fill`, then step through it. What is different about key 7? Which other key is like it?
6. You are at some letter in the middle of the string. What is the one thing you need to know about the letters before it?
7. Show `walk` and step to the space. What should happen to the key before, and why?
8. Step on. What does `c` compare itself with?
9. What is the key before when you reach the very first letter?
10. Now show `forget`. Stop at the space and ask what will go wrong. Then step on to check.
11. How does the time grow with the string? How long can the answer get?

## Traps

- **Forgetting the key at a space.** Ask: "Is the space in the output?" Let them run `space-between-runs`.
- **Writing a `#` for the space itself.** Spaces are dropped, so they write nothing. Let them run `spaces-around`.
- **Comparing letters instead of keys.** Two different letters can sit on one key, as h and i do. Let them run `example-1`.
- **Putting a `#` between every pair.** Letters on different keys get nothing. Let them run `example-3`.
- **Three letters on every key.** Keys 7 and 9 hold four. Let them run `wxyz-run`.

## Prerequisites

- A loop over a string, and skipping a character.
- Repeating a character and joining strings.
- A map, or an array with one slot for each letter.
