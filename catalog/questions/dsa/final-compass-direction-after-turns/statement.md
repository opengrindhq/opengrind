You are given a string `moves` made only of the characters `L` and `R`. A pointer starts facing the heading labelled `N`.

The four headings in clockwise order are `N`, `E`, `S`, `W`, and then back to `N`.

Each `L` turns the pointer one heading to the left (anticlockwise). Each `R` turns it one heading to the right. Apply the turns in order.

Return the letter of the heading the pointer faces at the end: `N`, `E`, `S` or `W`.

## Constraints

- `0 <= moves.length <= 10^5`
- Each character of `moves` is `L` or `R`
