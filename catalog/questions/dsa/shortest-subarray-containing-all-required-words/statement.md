You are given a list of words, `words`, and a list of required words, `required`. A run is one or more words that sit next to each other in `words`.

Find the shortest run that contains every word in `required` at least once. Return the number of words in it, or -1 if no run contains them all.

<figure data-figure="question"></figure>

The required words may appear in any order in the run. The run may also hold other words, and the same word more than once.

## Constraints

- `1 <= words.length <= 10^5`
- `1 <= required.length <= 50`
- Each word has between 1 and 10 characters.
- The words in `required` are distinct.
- A required word may be missing from `words`.
