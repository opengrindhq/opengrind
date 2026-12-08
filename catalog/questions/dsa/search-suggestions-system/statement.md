A shop keeps a list of product names. A customer types a search word one letter at a time. After each letter, the shop shows up to three product names that begin with everything typed so far.

Return one list for each letter typed. Each list holds the names that begin with that text, in alphabetical order. If more than three names match, show only the three smallest. If none match, the list is empty. The search word may be longer than any product name.

## Constraints

- `1 <= products.length <= 1,000`
- `1 <= products[i].length <= 3,000`
- `1 <= sum of products[i].length <= 2 * 10^4`
- Every product name is different.
- `1 <= search_word.length <= 1,000`
- Product names and the search word use only lowercase English letters.
