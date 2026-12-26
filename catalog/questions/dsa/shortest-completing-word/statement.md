You are given a string `license_plate` and a list of strings `words`. Return the shortest word that completes the plate.

A word completes the plate when it has every letter on the plate. If a letter is on the plate several times, the word needs at least that many copies of it. The word may have other letters too, and the order of the letters doesn't matter.

Ignore the digits and spaces on the plate. Upper and lower case count as the same letter.

<figure data-figure="question"></figure>

At least one word always completes the plate. If several words that complete the plate are equally short, return the one that comes first in `words`.

## Constraints

- `1 <= license_plate.length <= 7`
- `license_plate` contains digits, letters (uppercase or lowercase), and spaces
- `1 <= words.length <= 1000`
- `1 <= words[i].length <= 15`
- `words[i]` has only lowercase English letters
- At least one word in `words` completes the plate
