Build a search box that suggests sentences while the user types. Implement the class `AutocompleteSystem`:

- `AutocompleteSystem(sentences, times)` starts with stored sentences. `sentences[i]` has already been typed `times[i]` times.
- `input(c)` takes the next character typed.
  - If `c` is `#`, the typed text is finished. Add one to its count, or store it with a count of one if it is new. Then clear the typed text and return an empty list.
  - Otherwise, add `c` to the typed text. Return the stored sentences that start with the typed text, best first, and at most three of them.

A higher count is better. For equal counts, the sentence that comes first in alphabetical order is better, where a space comes before every digit and a digit before every letter. A sentence that is exactly the typed text matches too.

<figure data-figure="question"></figure>

## Constraints

- `sentences` has at most 100 items and may be empty. Each has 1 to 100 characters, and no two are the same.
- `times` has the same length as `sentences`, and each value is between 1 and 50,000.
- `c` is a lowercase letter, a digit, a space or `#`. Sentences use the same characters, except `#`.
- `input` is called at most 5000 times.
- Each text finished with `#` has 1 to 100 characters, so `#` never comes with nothing typed.
