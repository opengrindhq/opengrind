## Pattern

A structure built once, then many quick questions about pairs of items in it.

## Key insight

Most of the work can be done before the questions arrive. Keep, for each word, its sorted places. Then each question only walks two short lists, and the closest pair always sits next to each other once the two lists are merged.

## Questions that lead there

1. If there are 5,000 questions and each one reads 30,000 words, how much work is that?
2. What could you record once, when the list arrives, to make a question cheaper?
3. For one word, what does its list of places look like?
4. Walk two such lists together. Which place should you move on from, and why?
5. Could the closest pair ever be two places that are not neighbours in the merged order?

## Traps

- **Looking only forward.** Ask: "Can the second word come before the first one?" Let them run `forward-only-trap`.
- **Remembering only the first place.** Ask whether a later place could be closer. Let them run `first-occurrence-trap`.
- **Repeated words.** A word may appear many times, and the answer depends on the closest pair. Ask how many places each word has. Let them run `repeats-of-three`.

## Prerequisites

- Lists and dictionaries (maps from a key to a list).
- Walking two sorted lists together.
