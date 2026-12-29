Take a lowercase string `word`, indexed from 0.

Two letters clash when they are equal, or when they sit next to each other in the alphabet. So `c` clashes with `b`, `c` and `d`. The alphabet does not wrap around, so `z` never clashes with `a`.

<figure data-figure="question"></figure>

One change replaces the letter at one position with any lowercase letter you like. Return the fewest changes that leave no two neighboring letters clashing.

## Constraints

- `1 <= word.length <= 100`
- `word` uses only lowercase English letters.
