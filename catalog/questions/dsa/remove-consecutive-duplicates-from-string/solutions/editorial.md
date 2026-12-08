## Keep a letter only when it changes

Walk the string once, left to right, and build the answer as you go. Keep a letter when the answer is empty or when it differs from the last letter in the answer. Skip it otherwise.

This works because equal letters that touch form a run. The first letter of each run is the one you keep. Every later letter in that run matches the last kept letter, so it is skipped. Letters further back never matter, and a letter that returns after a different one starts a new run, so it is kept.

Walkthrough on `aabbbcdd`:

| Letter | Last kept | Action | Answer |
|---|---|---|---|
| a | (none) | keep | a |
| a | a | same, skip | a |
| b | a | differs, keep | ab |
| b | b | same, skip | ab |
| b | b | same, skip | ab |
| c | b | differs, keep | abc |
| d | c | differs, keep | abcd |
| d | d | same, skip | abcd |

The answer is `abcd`.

Each letter is looked at once and each check is constant work, so the time is O(n). The answer can be as long as the input, so the space is O(n) for the output.

A stack that cancels equal pairs solves a different problem: a run of two would vanish instead of shrinking to one letter. A set that keeps each letter once would also drop the second b in `abab`, and that letter is not a neighbour of the first.
