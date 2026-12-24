## Pattern

One-dimensional dynamic programming: cut a row into pieces by trying every last piece.

## Key insight

Every arrangement ends with some last shelf. The books in front of it are the same question with fewer books, and their lowest height is already worked out. So add the last shelf's tallest book to that, for every last shelf that fits, and keep the smallest total.

## Questions that lead there

1. Show `question`. What decides how high one shelf is?
2. The order is fixed. So what is left to choose?
3. What would you try first? If they pack each shelf full, show `fill-up`, then step through it.
4. The total was 14. Which book would you move to get 11, and why does that help?
5. How many ways are there to split `n` books into shelves? What work do those splits repeat?
6. Look only at the last shelf. Which book must it end with? Which books could it start with?
7. Once you pick its first book, what do you need to know about the books in front?
8. Show `last-shelf`, then step through box 2. Where does each number in the sum come from?
9. At box 3, a taller book joins the shelf and the total gets worse. At box 4, the same book joins and the total gets better. What changed?
10. Why can we stop as soon as the shelf is too thick?

## Traps

- **Packing every shelf full.** Ask: "Which shelf does the tallest book end up on, and who else could have used that height?" Let them run `greedy-pack-trap`.
- **Stopping at a taller book.** The shelf grows, but the shelves in front may shrink by more. Let them run `taller-book-joins`.
- **Stopping when the shelf is exactly full.** A shelf may hold books up to its full width. Let them run `single-book-exact-fit`.
- **Adding up the heights on a shelf.** Only the tallest book counts. Let them run `all-books-fit-one-shelf`.

## Prerequisites

- Arrays and nested loops.
- Keeping answers to smaller questions and building on them.
