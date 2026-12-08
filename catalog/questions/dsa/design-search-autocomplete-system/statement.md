Build a search box that suggests what the user is typing. Implement the class `AutocompleteSystem`.

- `AutocompleteSystem(sentences, times)` starts with stored sentences. `sentences[i]` has already been typed `times[i]` times. The list may be empty.
- `input(c)` takes one character `c`. The characters used are lowercase letters, the space, and `#`.
  - If `c` is `#`, the text typed so far is finished. Store it as a sentence and add one to its count, so a new sentence starts at a count of one. Then clear the typed text and return an empty list.
  - Otherwise, add `c` to the typed text. Return up to three stored sentences that start with the typed text, best first: a higher count comes first, and for equal counts the sentence that comes first in alphabetical order comes first. A space sorts before every letter.
- A stored sentence can match even when it is exactly the typed text.

## Constraints

- `sentences` has at most 100 items. Each sentence has 1 to 100 characters, and no two stored sentences are the same.
- `times` has the same length as `sentences`, and each value is between 1 and 50000.
- `input` is called at most 5000 times.
- Each text finished with `#` is between 1 and 100 characters long, so `#` is never sent with nothing typed.
