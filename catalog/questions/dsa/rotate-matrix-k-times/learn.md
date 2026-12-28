## Pattern

Layer by layer: treat each ring of the matrix as a list that closes on itself, and move the whole list along in one go.

## Key insight

An element never leaves its ring, and each turn moves it one place. So K turns are one move of K places along that ring's list, and only K modulo the ring's length counts.

## Questions that lead there

1. Show `question`. After one turn, where is the 1? Which value takes its old cell?
2. How would you do one turn of one ring in code? What do you need to save before you write?
3. Show `turns` and step through it. What does the code do again for every turn?
4. Stop on the last step. Why does the inner ring look as it did at the start?
5. How many writes is that for 200,000 cells and 100,000 turns?
6. If you write a ring's cells as a list, clockwise, what does one turn do to the list? What do K turns do?
7. Show `list-ring` and step through its first four steps. Why do the other sides skip a corner?
8. The outer ring has 12 cells and the inner one has 4. How far does each one move when K is 4? Show the rest of `list-ring`.
9. Which place in the list does place 0 take its value from? Show `write-back`, then step through it.
10. Why copy the values before writing? Which step of `write-back` would go wrong without the copy?

## Traps

- **Using K without the remainder.** Ask what happens when you split a list of six at seven places from its end. Let them run `wrap-trap`.
- **Turning the row left in the middle.** Ask how many rings a matrix of three rows really has that can move. Let them run `inner-row-stays`.
- **Listing a corner twice.** Each side must start one past the last corner. Let them run `two-by-two`.
- **Writing without a copy.** The second cell then reads a value the first write has already replaced. Let them run `example-1`.
- **Moving the wrong way.** A cell takes its value from places back, not ahead. Let them run `four-by-two`.

## Prerequisites

- Reading and writing cells of a matrix by row and column.
- The remainder of a division, and using it to wrap an index around a list.
