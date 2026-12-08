Take a lowercase string `word`, indexed from 0.

A change replaces the letter at one position with any lowercase letter. Two letters clash when they are equal, or when they sit next to each other in the alphabet, so `c` clashes with `b`, `c` and `d`. Letters do not wrap around, so `z` never clashes with `a`.

Find the fewest changes that leave no two neighboring letters clashing. Changed letters can be any lowercase letters, so you pick them to avoid clashes.

## Constraints

- `1 <= word.length <= 100`
- `word` uses only lowercase English letters.
