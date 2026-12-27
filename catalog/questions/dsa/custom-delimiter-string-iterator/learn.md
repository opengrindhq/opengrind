## Pattern

Walk a text with a cursor, taking one piece per call, and keep a flag for the last piece.

## Key insight

The next piece starts right after the delimiter that ended the last one, so one position is enough to find it. The last piece has no delimiter after it. So the position can't say whether that piece has been returned, and a flag must.

## Questions that lead there

1. Show `question`. What should each of the four calls return? Which of them return an empty piece?
2. How many pieces does a text with three delimiters have? Does that change if one of them is at the very end?
3. What is the simplest way to answer the calls? What does it do before anyone asks for a piece?
4. After one piece is returned, where does the next one start? So what must be remembered between two calls?
5. Show `walk`, then step to the first call of next. Where did the search start, and where did it stop?
6. Step to the second call of next. What does the search find, and what is the piece?
7. After "c" is returned, where is pos? Is a piece left? Step once more and see.
8. Step to the end. When did finished change, and why only then?
9. What if has_next only checked that pos is inside the text? Show `still-inside-trap`, then step through it. How many pieces would a caller get?
10. How often is each character searched over all the calls?

## Traps

- **Asking whether pos is inside the text.** Ask what is left right after the last delimiter. Let them run `only-delimiters`.
- **Skipping empty pieces.** Ask what lies between two delimiters in a row. Let them run `example-2`.
- **Stopping on the delimiter, not past it.** Ask what the next search finds if pos stays there. Let them run `example-1`.
- **Cutting the last piece with a failed search.** In Python and JavaScript a search that finds nothing gives -1, and using that as the end cuts the piece wrongly. Let them run `single-piece`.
- **Cutting the front off the text each time.** It gives the right answers, so no test names it. Ask how many characters each cut copies.

## Prerequisites

- Finding a character in a string from a given position.
- Taking a part of a string by its start and end.
- Writing a class that remembers its state between calls.
