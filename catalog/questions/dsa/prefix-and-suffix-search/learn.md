## Pattern

Answering many queries fast by doing the work for all possible queries ahead of time.

## Key insight

The parts of a query are short, so there are only a few possible (prefix, suffix) pairs for each word. Recording the pairs of every word in a map before any query arrives makes each query one lookup. Words added later overwrite earlier ones, so the map holds the largest index for each pair.

## Questions that lead there

1. If you scan every word for every query, how much work is that for the limits?
2. How long can a word be? How many prefixes does it have, and how many suffixes?
3. What is the total number of (prefix, suffix) pairs for one word?
4. If you record those pairs before the queries, what does one query cost?
5. When two words fit the same pair, which index should the map keep?
6. How do you keep the prefix and the suffix apart in one key?

## Traps

- **Joining the prefix and suffix with nothing between them.** Two different splits can make the same text. Let them run `joined-keys`.
- **Keeping the first word that fits a pair.** The answer must be the largest index. Let them run `latest-wins`.
- **Scanning every word on each call.** It is correct, but it does the same scan again and again. Ask how many checks that is at the limits, and let them time it on `max-same-words`.

## Prerequisites

- Hash maps: store a value under a key and look it up in one step.
- Prefixes and suffixes of a string, and what it means for a word to start or end with them.
- Designing a class whose constructor does the work and whose method answers quickly.
