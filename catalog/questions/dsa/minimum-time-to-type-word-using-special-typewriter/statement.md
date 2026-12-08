A typewriter has the lowercase letters `a` to `z` arranged in a circle, so `z` sits right next to `a`. A pointer sits on one letter at a time. The pointer starts on `a`. A letter can only be typed while the pointer sits on it.

Each second you can do one of two things. You can move the pointer one letter clockwise or one letter counterclockwise. Or you can type the letter under the pointer.

Given `word`, return the fewest seconds needed to type all of its letters, in order.

## Constraints

- `1 <= word.length <= 100`
- `word` has only lowercase English letters.
