To shift a string, move every one of its letters forward in the alphabet by the same amount. After `z` comes `a` again, so moving `z` forward by 1 gives `a`.

You are given a list of strings, `strings`. Two strings belong together when shifting one of them gives the other. Put all the strings that belong together into one group, and return the list of groups.

<figure data-figure="question"></figure>

- A shift keeps the length, so strings of different lengths never belong together.
- A string that belongs with no other is a group on its own.
- A string can appear more than once. Keep every copy, all in the same group.
- The groups can come in any order, and so can the strings inside a group.

## Constraints

- `1 <= strings.length <= 200`
- `1 <= strings[i].length <= 50`
- `strings[i]` has only lowercase English letters.
