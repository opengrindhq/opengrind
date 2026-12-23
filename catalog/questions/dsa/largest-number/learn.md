## Pattern

Sorting with a custom comparator: decide which of two pieces goes first by how the result reads, and let a sort do the rest.

## Key insight

For two pieces, write them side by side both ways. The joins have the same length, so the bigger one says which piece goes first. That test never contradicts itself, so a sort can use it.

## Questions that lead there

1. Show `question`. What can you change, and what stays fixed?
2. Take 9 and 34. Which order reads bigger? Does the bigger value lead?
3. So the first digits matter. What if we sort the pieces like words in a dictionary, largest first? Show `text-order`, then step through it.
4. In the last step, which digits changed when the two pieces swapped places? Which stayed where they were?
5. How would you decide, for any two pieces, which one goes first?
6. Both joins have the same length. How does that help you compare them?
7. How would you build the whole answer with only that test? Show `pick-best`, then step through it.
8. What do the orange tests tell you about this way of working?
9. If 34 goes before 12, and 12 goes before 121, do you need to test 34 against 121? Show `sort-pairs`, then step through it.
10. What does the number begin with if every piece is zero?

## Traps

- **Sorting by value.** Ask which of 9 and 34 should come first once they are joined. Let them run `nine-thirty-four`.
- **Sorting as text.** Ask whether 12 or 121 should come first, and why. Let them run `prefix-pair`.
- **A string of zeros.** Ask what their code returns when every number is zero. Let them run `all-zeros`.
- **A comparator that never says "equal".** Ask what it returns for (a, b) and for (b, a) when the two pieces are equal.

## Prerequisites

- Sorting with a comparison of your own.
- Joining strings, and how two strings of the same length compare.
