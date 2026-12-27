## Pattern

A hash map lookup during a single scan of a string.

## Key insight

A bracket pair already says which key it needs. So read the text once and look up each key when you meet it, and never search the text for a key.

## Questions that lead there

1. Show `question`. What happens to a plain letter, and what happens to a bracket pair?
2. How would you do it by starting from the list of known keys? Show `key-by-key`, then step through it.
3. In that picture, which passes changed the text? What did the other passes cost?
4. How many characters is that for 100,000 keys and 100,000 characters of text?
5. Turn it around. Standing at an opening bracket, how do you find out which key is needed?
6. What would you build first, so that a key gives its value at once?
7. Show `one-scan`, then step through it. After a bracket pair, where does the scan go on, and why there?
8. What does the scan write when the table has no such key? Show `echoed-key` and find the step that goes wrong.
9. Why is the first closing bracket always the right one here?

## Traps

- **Writing an unknown key's own name.** Ask what a pair becomes when its key is not in the list. Let them run `unknown-key-trap`.
- **Going on from inside the pair.** After the lookup, moving on by one copies the key and its closing bracket as text. Let them run `lone-bracket-no-keys`.
- **Replacing a key without its brackets.** The same letters may stand outside a pair. Let them run `letters-outside`.
- **Leaving unknown pairs in place.** This happens when replacing key by key without a last pass. Let them run `one-unknown`.
- **Matching a key by its first letters.** Taking the first known key that the pair starts with picks the wrong one. Let them run `prefix-key`.

## Prerequisites

- Hash maps: storing a value under a key, and a default when the key is missing.
- Reading a string by position, and taking the part between two positions.
