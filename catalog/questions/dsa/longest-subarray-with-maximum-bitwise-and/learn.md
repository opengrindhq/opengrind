## Pattern

Work out the best possible value first, then ask which pieces can reach it. That turns a question about ANDs into one count over the list.

## Key insight

An AND is never larger than any number in its piece. So the best AND is the largest number, and a piece reaches it only if every number in it equals that number. The answer is the longest run of neighbours that all equal it.

## Questions that lead there

1. Show `question`. What is the AND of the two 6s? And of the 6 and the 1 next to it?
2. How would you find the answer with no cleverness at all? Show `every-piece`, then step through it.
3. How many pieces does a list of 100,000 numbers have? In our small grid, did an AND ever rise when its piece grew?
4. Show `only-loses` with the first stage only. Can a 0 in a column turn back into a 1? Then show the ones that were cleared.
5. So what is the largest AND any piece could have? Which piece is sure to reach it?
6. What happens if a piece holds one smaller number? Show the last stage of `only-loses`.
7. Which numbers must a winning piece be made of? Do you still need to work out any AND?
8. What do you keep from one number to the next? Show `one-pass`, then step through it. Ask which pieces each number settles.
9. When must `best` be updated? Show `late-record`, then step through it. What ends the last run?

## Traps

- **Counting every copy of the largest number.** Ask: "What is the AND of a piece that holds both 3s?" Let them run `spread-maximum`.
- **Updating best only at a smaller number.** Ask: "What ends the last run?" Let them run `trailing-run`.
- **Trying every piece.** It is correct, but 100,000 numbers have about five billion pieces. Let them time it on `max-planted-run`.

## Prerequisites

- Bitwise AND, and reading a small number in binary.
- Reading a list once while keeping a count.
- Pieces of neighbouring numbers, and how many a list has.
