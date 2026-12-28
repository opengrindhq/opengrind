You are given an array of strings, `arr`, and a non-empty string, `target`. Return the string in `arr` that contains `target` the most times.

Matches may overlap. In `aaa`, the target `aa` occurs twice: at position 0 and at position 1.

If several strings tie for the most, return the one that comes first in `arr`. This includes the case where no string contains `target`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 1000`
- `0 <= arr[i].length <= 1000`
- `1 <= target.length <= 100`
- Strings may contain any characters, including spaces and letters outside a to z. Upper and lower case letters are different.
