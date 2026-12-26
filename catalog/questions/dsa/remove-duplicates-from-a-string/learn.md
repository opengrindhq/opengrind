## Pattern

One pass over the string that keeps the first copy of each letter, using a record of the letters kept so far.

## Key insight

A letter stays only if no equal letter came before it. A record of the letters kept answers that with one look, so there is no need to read the string again.

## Questions that lead there

1. Show `question`. Which letters are repeats, and what is left when they go?
2. For one letter, what do you have to know before you can keep it?
3. How would you find that out with nothing but the string? Show `look-back`, then step through it.
4. Which letters are read again and again? How long does that take when the first copy is far back?
5. Do you need to know where the first copy is, or only that there was one?
6. What could you remember as you go, so that one look is enough? Show `one-look`, then step through it.
7. When a letter's box is white, how can you be sure that no equal letter came before?
8. How many letters can the record hold at most?
9. What happens if you keep the last copy of each letter instead? Show `last-copy`, then step through it.
10. And if you compare with the last letter kept only? Show `letter-before`, then step through it.

## Traps

- **Keeping the last copy.** Ask: "Which copy of a letter does the question keep?" Let them run `mirror`.
- **Checking only the last letter kept.** Ask: "Must a repeat stand next to its first copy?" Let them run `repeated-block`.
- **Reading the earlier letters again each time.** Ask: "How many letters does each z read when 200,000 a letters come first?" Let them run `two-blocks`.
- **Adding to the record before looking.** Ask: "What does the record say about a letter you have just added?" Let them run `single-letter`.

## Prerequisites

- Reading a string one letter at a time, and building the answer as you go.
- Sets: adding a letter, and asking whether a letter is in it.
