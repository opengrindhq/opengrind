Given the value of an HTTP Accept-Language header, return its language tags from most preferred to least preferred.

<figure data-figure="question"></figure>

The header is a list of entries separated by commas. Each entry is a language tag, such as `en-US`, optionally followed by `;q=` and a weight. A weight is a decimal number from `0` to `1`, such as `0.8`. An entry with no weight has weight `1`. Spaces may come before or after an entry, but never inside one.

Return the tags ordered by weight, highest first. Tags with equal weights keep the order they have in the header. Drop every entry whose weight is `0`. If nothing is left, return an empty list. Return each tag without the spaces around it, exactly as written. If a tag appears twice, treat each entry on its own.

Weights are compared by value, so `1`, `1.0` and a missing weight are all equal, and `0.0` is `0`.

## Constraints

- The header has between `1` and `4,000` entries.
- The header is at most `100,000` characters long.
- Each tag is non-empty and uses only letters, digits and hyphens.
- Each weight has at most three digits after the decimal point, and is absent or from `0` to `1`.
