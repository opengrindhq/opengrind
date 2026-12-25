A friend types his name on a keyboard with sticky keys. Each time he presses a key, its letter comes out one or more times in a row.

You get his `name` and the text that came out, `typed`. Return `true` if typing the name once, letter by letter, could have given exactly that text. Return `false` if it couldn't.

<figure data-figure="question"></figure>

Every letter of the name is pressed, in order, and nothing else is. A double letter in the name is two presses, so it gives at least two letters.

## Constraints

- `1 <= name.length, typed.length <= 1000`
- `name` and `typed` contain only lowercase English letters.
