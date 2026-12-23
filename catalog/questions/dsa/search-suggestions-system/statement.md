A shop has a list of product names. A customer types a search word one letter at a time. After each letter, show up to three product names that start with everything typed so far.

<figure data-figure="question"></figure>

Return one list for each letter typed, in order. Each list holds the matching names in alphabetical order. If more than three names match, keep only the three that come first alphabetically. If none match, the list is empty.

A name that equals the typed text is a match. The search word may be longer than every product name.

## Constraints

- `1 <= products.length <= 1,000`
- `1 <= products[i].length <= 3,000`
- `1 <= sum of products[i].length <= 2 * 10^4`
- Every product name is different.
- `1 <= search_word.length <= 1,000`
- Product names and the search word use only lowercase English letters.
