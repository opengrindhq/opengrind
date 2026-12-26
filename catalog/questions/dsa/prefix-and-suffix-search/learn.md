## Pattern

Work out the answer to every possible question once, before the calls, and store it in a hash map.

## Key insight

A word of at most seven letters has at most seven prefixes and seven suffixes, so it can fit at most 49 different calls. Store the word's index under each of those pairs. Words are stored in index order, so the last one to write a pair has the largest index. A call is then one lookup.

## Questions that lead there

1. Show `question`. Two words fit the first call. Which index comes back, and why?
2. What is the plainest way to answer one call? Show `scan`, then step through the first row.
3. Step through the other two rows. How many checks did three calls take? What about 10,000 calls on 10,000 words?
4. The words never change between calls. What could you work out before the first call?
5. How many prefixes can a word of seven letters have, and how many suffixes? So how many pairs?
6. Which pairs does "ab" have? Show `build`, and step through its two starts.
7. "aab" also starts with "a" and ends with "b". What should happen to the 0 that is there? Take the next step.
8. Finish `build`. What does a blank cell mean?
9. So what does a call have to do? Show `lookup`, then step through it.
10. If the prefix and the suffix become one key, how do you keep them apart?

## Traps

- **Joining the prefix and suffix with nothing between them.** Ask which two pairs both join to "abc". Let them run `joined-keys`.
- **Keeping the first word that fits a pair.** Ask which index the call wants when several words fit. Let them run `latest-wins`.
- **Leaving out pairs that overlap.** Ask whether "aaa" both starts and ends with "aa". Let them run `overlap-whole`.
- **Scanning every word on each call.** It is correct, but it does the same work on every call. Let them time it on `max-same-words`.

## Prerequisites

- Hash maps: storing a value under a key and finding it again in one step.
- Prefixes and suffixes: the first few letters of a word, and the last few.
- A class whose constructor prepares what its method reads.
