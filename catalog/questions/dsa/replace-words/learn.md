## Pattern

Many short patterns to match against the start of many words. Read each word once, from its first letter, and stop as soon as the answer is known.

## Key insight

Roots are prefixes. Organise them so that walking a word letter by letter shows, at each step, which roots it could still match. The first root you pass is the shortest one, so the walk can stop there.

## Questions that lead there

1. Take one word and one root that it starts with. How many letters did you have to compare, and how many roots did you check in total?
2. If two roots both start a word, which one does the question want?
3. When you read a word from the front, what can you say about the roots that share its first two letters?
4. What structure keeps those shared starts together, so the walk never repeats a letter comparison?

## Traps

- **Taking the first matching root in the list.** Ask: "Does the list come in order of length?" Let them run `shortest-wins`.
- **Taking the longest matching root.** Ask: "The question asks for the shortest root. Which of the two does it want?" Let them run `longest-trap`.
- **Forgetting words that match nothing.** Ask: "What should a word become when no root starts it?" Let them run `no-match`.

## Prerequisites

- Strings and splitting a sentence into words.
- Nested maps or arrays, used as a tree.
