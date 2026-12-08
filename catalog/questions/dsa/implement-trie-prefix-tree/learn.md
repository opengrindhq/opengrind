## Pattern

Store the words by their letters, so that words with a common beginning share the same steps.

## Key insight

Walking down a path of letters answers a prefix question in one pass, because a prefix is any path that exists. A whole word is a path that also ends at a node marked as the end of a word. Both questions cost time in proportion to the length of the text asked about, not the number of stored words.

## Questions that lead there

1. How many stored words must you look at to answer one prefix question, if you keep a plain list?
2. Which stored words share the same first letter? What about the same first two letters?
3. If you follow the letters of "app" and stop, what have you found?
4. How can a path for "apple" tell you whether "app" was also added on its own?
5. What should a node store for each letter that can come after it?
6. What is the cost of one search, in terms of the word's length?

## Traps

- **Forgetting the end marker.** A path for "apple" also exists for "app", so without a mark, search says "app" was stored. Let them run `prefix-not-word`.
- **Matching whole words for prefixes.** A prefix question only needs the path to exist. Let them run `starts-with-trap`.

## Prerequisites

- Dictionaries or arrays indexed by a letter.
- Walking a path one step at a time.
