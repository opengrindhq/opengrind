You have a word, indexed from 0, and a step size `k`. Every second you do exactly two things, in this order:

- Remove the first `k` letters of the word.
- Add any `k` letters to the end of the word.

The letters you add don't have to match the ones you removed. Both steps happen every second, with no exceptions. You choose the added letters freely, aiming to be back at the start as soon as possible.

Return the smallest time greater than zero, in seconds, at which the word is exactly as it was at the start.

## Constraints

- `1 <= word.length <= 10^6`
- `1 <= k <= word.length`
- `word` contains only lowercase English letters.
