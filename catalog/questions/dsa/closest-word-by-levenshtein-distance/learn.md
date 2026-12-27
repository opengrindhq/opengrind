## Pattern

Dynamic programming over two words, with one cell for each pair of starts, run once for each candidate while keeping the best.

## Key insight

The last letters of the two words must end up equal. They match for free, or one delete, insert or replace fixes them. Each choice leaves a shorter pair of starts, so every cell comes from three cells already filled.

## Questions that lead there

1. Show `question`. How many edits does each word need? Which two tie, and which of them should win?
2. Take `sea` and `eat`. They differ at every place. Does that mean three edits?
3. If two words end in the same letter, what does it cost to make the ends agree?
4. If the ends differ, which three edits could fix them? What is left of each word after each one?
5. How many different pairs of starts are there for two words of 20 letters?
6. What does it cost to start from an empty word? To end at one?
7. Show `distance` and step through it. Which cell is a delete, which an insert, and which a replace? Why is a match free?
8. Look at the crossed-out rows. Which rows does the next cell read? How much do we have to keep?
9. Show `closest` and step through it. Why does the second word take over from the first?
10. What would change if the second word came later in the alphabet?

## Traps

- **Comparing the words place by place.** Ask what one deleted letter does to every letter after it. Let them run `example-4`, where that count puts both words at 3 and the empty word wins.
- **Keeping the first word on a tie.** Ask which of two equally close words the task wants. Let them run `tie-trap`.
- **Leaving the top row at zero.** Ask what it takes to turn an empty query into a word of three letters. Let them run `empty-query-longer`.
- **Counting a replace as a delete and an insert.** Ask how many edits turn one letter into another. Let them run `typical-spelling`, where that count ties the right word with one that is 2 away.

## Prerequisites

- A two-dimensional table filled row by row.
- Reading a word by position.
- Keeping the best item in one pass, with a rule for ties.
