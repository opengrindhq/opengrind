You are given a string `license_plate` and a list of strings `words`. Find the shortest word in `words` that matches the plate.

A word matches the plate when it covers the plate's letters. Digits and spaces on the plate do not count, and upper and lower case are the same letter. Where the plate lists a letter several times, the word needs at least that many copies of it.

Return the shortest matching word. At least one word is guaranteed to match. When two matching words have the same length, return whichever comes first in `words`.

## Constraints

- `1 <= license_plate.length <= 7`
- `license_plate` contains digits, letters (uppercase or lowercase), and spaces
- `1 <= words.length <= 1000`
- `1 <= words[i].length <= 15`
- `words[i]` has only lowercase English letters
- At least one word in `words` matches the plate
