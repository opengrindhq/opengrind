## Pattern

One pass over a list, comparing one chosen entry of each item and counting the matches.

## Key insight

Every item keeps its fields in the same order, so the rule key picks the same position in all of them. Turn the key into a position once, and each item needs one comparison.

## Questions that lead there

1. Show `question`. Which field of an item does this rule look at? Which fields can you ignore?
2. An item is a plain list with no labels. How do you know which entry is its color?
3. Say you ask about the key again for every item. Is that correct? What does it repeat?
4. Is the color at the same position in every item? So when do you need to look at the key? Show `one-column`, then step through it.
5. The key is now name. What changes, and what stays the same? Show `another-key`, then step through it.
6. Could we skip the position and look for the value anywhere in the item? Show `any-field`, then step through it.
7. One item matches. Can you stop there? Show `keep-going`, then step through it.
8. What does the count hold at the end when nothing matches?

## Traps

- **Accepting the value in any field.** Ask: "Does red as a color count when the rule asks for the type red?" Let them run `any-field-trap`.
- **Stopping at the first match.** Ask what the answer is when all three items match. Let them run `first-match-trap`.
- **Counting identical items once.** Ask whether two identical items count as one or two. Let them run `twin-items`.

## Prerequisites

- Lists of lists, and reading an entry by its position.
- Counting in a loop.
- Turning a word into a number, with a small map or a few `if` checks.
