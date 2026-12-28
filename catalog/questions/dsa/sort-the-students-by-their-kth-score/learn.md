## Pattern

Sorting by a key: one value from each row decides the order, and the whole row follows it.

## Key insight

Only the score on exam `k` decides where a student goes. Tie that score to its row before anything moves, and the row can follow it unchanged.

## Questions that lead there

1. Show `question`. Who comes first, and who comes last? Which numbers did you look at to decide?
2. Student 2 has the best score on exam 0. Does that help them?
3. Suppose we sort only the orange scores and leave the rest where they are. Whose row does 83 land in?
4. So what must each score remember before it moves?
5. Show `whole-rows` up to the sorted pairs. What does the number under each score tell you?
6. Step through the rest. How do you know the row being placed belongs right there?
7. Which parts of this take one pass, and which part costs the most?
8. Show `text-order`, then step through it. Why does 9 come out on top?
9. How would you write the comparison in your language, highest first, with numbers?

## Traps

- **Lowest first.** Ask which end a sort starts from when you give it no direction. Let them run `ascending-column`.
- **Sorting each column on its own.** Ask: "Take the top row of your answer. Which student got all of those scores?" Let them run `middle-exam`.
- **Mixing up the row and the exam.** The exam index picks a place inside each row, not a row. The first example comes out right by luck even with this mistake. Let them run `middle-exam` for this one too.
- **Comparing scores as text.** Ask how 9 and 100 compare one character at a time. Let them run `mixed-digits`.

## Prerequisites

- Reading a table as a list of rows, where `score[i][j]` is row `i`, place `j`.
- Sorting a list by a chosen value, in either direction.
