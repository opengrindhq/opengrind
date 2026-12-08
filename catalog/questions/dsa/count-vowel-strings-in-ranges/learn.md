## Pattern

Answer many range questions over one list, where each question asks about a range of the list rather than a single item.

## Key insight

Each word's answer does not depend on the query, so test each word once and store running totals. A range is then the total at its end minus the total just before its start.

## Questions that lead there

1. What decides whether one word counts? Does it need the other words?
2. If you test every word in a range for each query, how much work is that for 100,000 queries?
3. Once every word is marked, what do you need to know about a range?
4. How can you get the number of marks in any range from numbers you stored once?
5. Where exactly does the range start and end, and which totals do you subtract?

## Traps

- **Checking only the start.** Ask: "Does a word that starts with a vowel and ends with a consonant count?" Let them run `starts-only-trap`.
- **Leaving out the last index.** Ask: "Is the word at index r inside the range?" Let them run `right-end-trap`.
- **Forgetting the one-letter word.** Ask: "What does a word of length one start and end with?" Let them run `single-vowel-word`.

## Prerequisites

- Arrays and a single pass over them.
- Running totals, and what they mean for a range.
- Reading a pair of inclusive indices.
