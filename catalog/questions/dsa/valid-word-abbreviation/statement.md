You can shorten a word by cutting out some runs of its letters and writing each run's length in its place.

- A run is one or more letters next to each other in the word.
- Two cut runs never touch: at least one kept letter stands between them.
- A length is written in digits, with no zero at the start.

So digits next to each other in an abbreviation always form one number: `12` means twelve letters, never one and then two.

Given `word` and `abbr`, return `true` if `abbr` can be made from `word` this way, and `false` otherwise. Cutting nothing is allowed, so a word is an abbreviation of itself.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(word) <= 20`
- `word` contains only lowercase letters.
- `1 <= len(abbr) <= 10`
- `abbr` contains only lowercase letters and digits.
- Every number in `abbr` fits in a 32-bit signed integer.
