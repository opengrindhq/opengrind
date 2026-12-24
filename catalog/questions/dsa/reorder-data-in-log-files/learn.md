## Pattern

Split the items into two kinds, sort only one of them with a two-part key, and keep the other in its input order.

## Key insight

Number lines are already in their final order, so only the word lines are sorted. Their key puts the text in front and the identifier behind it, so the identifier counts only when texts tie.

## Questions that lead there

1. Show `question`. Which lines have to be put in order, and which only have to stay in order?
2. How can you tell a word line from a number line by looking at one character? Which character?
3. If you read the lines from the top and drop each into its group, what order are the number lines in? Show `split`, then step through it.
4. What does a plain sort of the word lines compare first? Show `whole-line`, then step through it.
5. Which part of the line should be compared first instead?
6. When two texts are the same, what decides?
7. How could one value say both rules, in the right order? Show `keys`, then step through its keys.
8. After the sort, what is left to do with the number lines? Step to the end of `keys`.

## Traps

- **Comparing whole lines.** Ask: "Which part of the line does the sort read first?" Let them run `identifier-not-text`.
- **Leaving out the identifier.** Ask what happens to lines whose words are the same. Let them run `same-text-ids-out-of-order`.
- **Comparing only the first word.** Ask how "go" and "go go" compare. Let them run `prefix-text`.
- **Judging the kind from the identifier.** Ask which character decides the kind. Let them run `digit-led-identifiers`.
- **Sorting the number lines by the same key.** Ask whether they already have an order to keep. Let them run `all-number-lines`.

## Prerequisites

- Splitting a string at its first space.
- Comparing two strings in dictionary order.
- Sorting with a key or a comparison of your own.
