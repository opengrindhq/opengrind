## Pattern

Dynamic programming over two words: one cell for each pair of beginnings, filled from the cells for shorter beginnings.

## Key insight

When two letters differ, one change fixes them: a remove, an add or a swap. Each leaves a shorter pair of words, and there are few different pairs, so solve each once.

## Questions that lead there

1. Show `question`. The two words differ at every place. Does that mean four changes?
2. If the first letters are the same, what should you do with them?
3. If they differ, which three changes could fix that? After each one, how far have you moved in each word?
4. What does it cost when one word has run out?
5. Show `every-move` and step through it. What does each box add to the smallest answer under it? Which question is worked out twice?
6. How many different pairs of positions are there for two words of 500 letters?
7. Now take beginnings of the words. What does one cell of a table stand for? What goes in the top row and the left column?
8. Show `table` and step through it. Which cell is a remove, which is an add, and which is a swap? Why is a match free?
9. Show `two-rows` and step through it. Which rows does a new row read? What can be thrown away?

## Traps

- **Comparing the words place by place.** Ask what one removed letter does to every letter after it. Let them run `flaw-to-lawn`.
- **Counting a swap as two changes.** Ask how many changes turn one letter into another. Let them run `trap-replace`.
- **Leaving the top row at zero.** Ask what it takes to turn an empty word into a word of three letters. Let them run `trap-empty-first`.
- **Solving the same pair twice.** Ask how many different pairs there are. The plain recursion is too slow on `large-random`.

## Prerequisites

- Recursion, and what one call stands for.
- A two-dimensional table filled row by row.
- Reading a word by position.
