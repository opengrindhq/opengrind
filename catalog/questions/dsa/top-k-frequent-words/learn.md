## Pattern

Count first, then rank the counts with a single sort key.

## Key insight

The answer is the first k words in one order: count from high to low, then the word. Build the counts once, and the ranking is just a sort on the counts. Ties only change which word is next when the counts are equal.

## Questions that lead there

1. How would you find the number of times each word appears?
2. Once you have the counts, what order do you want the words in?
3. When two words have the same count, which one comes first?
4. Do you need every word in order, or only the first k?
5. If the list were very long and k very small, what could you keep track of?

## Traps

- **Ties broken by first appearance.** Counting tools keep equal counts in the order they were seen. Let them run `trap-first-seen`.
- **Reversed tie order.** Reversing a sort also reverses the alphabetical tie-break. Let them run `trap-reversed-ties`.

## Prerequisites

- Maps from a key to a count.
- Sorting with a custom key that has more than one part.
