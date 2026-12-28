## Pattern

Counting what is in front, while things keep moving: fixed slots in a long row, and a binary indexed tree (also called a Fenwick tree) that counts the occupied ones.

## Key insight

A number's position is how many numbers are in front of it. Moving a number to the front is slow only because the others shift back. Leave one free slot in front for each query, and only the queried number has to move. Then a query is one count and two changes, and counts of short blocks of slots make both fast.

## Questions that lead there

1. Show `question`. The first query is 2. Where is it, and what does the list look like afterwards?
2. What is the plainest way to answer every query? Show `shift-list`, then step through it.
3. In that picture, which numbers move at each query, and how many are there compared with the answer?
4. What does that cost for 1,000 numbers and 1,000 queries? And for 100,000 of each?
5. How could a number go to the front without the others shifting back? What would you need in front of the list?
6. How many free slots are enough? Show `free-slots`, then step through it.
7. The crossed-out slots are empty. How do you read the current list off the row?
8. How do you know which slot a number is in, without looking through the row?
9. What is still slow? How many slots might one count look at?
10. Show `blocks` up to the slots each block covers. Block 6 covers two slots and block 8 covers eight. What rule gives the length?
11. The 2 is in slot 5. Which blocks count the 5 slots before it? Show the blue blocks. Then show it leave and land: which counts go down, and which go up?
12. Show `with-blocks`, then step through it. Why do some blocks keep their count when a number moves?
13. What happens if you forget to write down the new slot? Show `stale-slot`, then step through it.

## Traps

- **Not writing down the new slot.** Ask: "The 2 has moved. Where will you look for it next time?" Let them run `repeat-same`.
- **Leaving the old slot marked.** Ask: "How many slots now say they hold that number?" Let them run `repeat-a-value`.
- **Recording after the move.** Ask: "Where is the number once it has moved?" Let them run `far-value`.
- **Counting the number itself.** Position 0 means nothing is in front. Let them run `single-query`.
- **Starting the free slot one too far back.** Ask: "With 4 queries, which slots are free, and who is in slot 4?" Let them run `mixed-queries`.

## Prerequisites

- Lists, and why putting something at the front shifts the rest.
- Running totals of a list, and why one change spoils many of them.
- Powers of two, and writing a number as a sum of them.
