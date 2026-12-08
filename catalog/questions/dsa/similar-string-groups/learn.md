## Pattern

Words are linked when they are close, and the question is how many separate clusters the links form. Links chain, so a cluster can be linked through words that are not close to each other.

## Key insight

Two words that are anagrams are friends exactly when they differ in two places. Once you can test a pair, you only need to remember which words have been joined, and the answer is the number of separate pieces left.

## Questions that lead there

1. Draw a dot for each word and a line for each friendship. What is the answer in pictures?
2. When are two anagrams friends? How many places do they differ in?
3. If A is a friend of B and B is a friend of C, must A and C be in the same group?
4. How many pairs are there for 300 words, and how many do you need to test?
5. Start with every word in its own group. What happens to the count each time you join two groups, and when does it stay the same?

## Traps

- **Comparing only neighbours.** Ask: "What if two friends sit far apart in the list?" Let them run `bridge-trio`.
- **Forgetting that a word is its own friend.** Ask: "Are two copies of the same word in one group?" Let them run `identical-pair`.

## Prerequisites

- Sets and dictionaries for quick lookup.
- Comparing strings letter by letter.
- Keeping track of which items have been joined, one join at a time.
