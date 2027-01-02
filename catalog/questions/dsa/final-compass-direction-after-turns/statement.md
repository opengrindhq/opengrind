You are given a string `moves` made only of the letters `L` and `R`. A pointer starts facing the heading `N`.

The four headings in clockwise order are `N`, `E`, `S`, `W`, and after `W` comes `N` again.

<figure data-figure="question"></figure>

Each `R` turns the pointer to the next heading clockwise. Each `L` turns it to the next heading anticlockwise. Apply the turns in order.

Return the letter of the heading the pointer faces at the end: `N`, `E`, `S` or `W`. If `moves` is empty, that is `N`.

## Constraints

- `0 <= moves.length <= 10^5`
- Each character of `moves` is `L` or `R`
