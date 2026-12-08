## Pattern

Compare each item with the one before it, and treat matching items as one run. Keep one item per run.

## Key insight

Anagrams are the same word in a different order, so each word has one shared form. Turn every word into that form, and two anagrams look the same. A change of form marks the start of a new run.

## Questions that lead there

1. Which words does a removal depend on: only the word before it, or any earlier word?
2. When one word is removed, what is the word before the next one?
3. What is the same about two words that are anagrams?
4. Can you change each word into a form that is equal for all its anagrams?
5. With that form, how many comparisons does one pass need?

## Traps

- **Checking against every earlier word.** Ask what happens to a word whose anagram is far back. Let them run `far-apart`.
- **Always comparing with the first word.** Ask which word a new run should be checked against. Let them run `second-group`.
- **Comparing which letters appear, not how many times.** Ask whether aaaa and aaa are anagrams. Let them run `repeated-letters`.
- **Treating a run of equal words as special.** Ask what happens to two equal words in a row, then to the same word again after another word. Let them run `stacked-runs`.

## Prerequisites

- Sorting the characters of a string.
- Walking a list while remembering one earlier value.
