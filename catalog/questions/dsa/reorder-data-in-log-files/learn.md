## Pattern

Split the items into two kinds, sort only one of them with a two-part key, and keep the other in its input order.

## Key insight

Number lines never need to be compared with each other, so they are left alone. The word lines are sorted by their text first, and by identifier only when the texts tie.

## Questions that lead there

1. What is the quickest way to tell a word line from a number line?
2. Do the number lines ever need to move relative to each other?
3. What should the word lines be sorted by?
4. When two word lines have the same words, what decides the order?
5. How can you get the number lines after the word lines without sorting them?

## Traps

- **Comparing whole lines.** Ask: "Which part of the line should decide first, the identifier or the words?" Let them run `identifier-not-text`.
- **Ignoring the identifier on ties.** Ask what happens to logs whose words are the same. Let them run `same-text-ids-out-of-order`.
- **Judging the kind from the identifier.** Ask which word decides the kind. Let them run `digit-led-identifiers`.
- **Sorting the number lines as well.** Ask whether they have an order to keep. Let them run `all-number-lines`.

## Prerequisites

- Splitting a string on a space.
- Sorting with a key that is a tuple of two values.
