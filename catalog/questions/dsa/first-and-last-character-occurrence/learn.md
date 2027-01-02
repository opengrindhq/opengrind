## Pattern

Single pass: read the input once, and keep only the few values the answer needs.

## Key insight

Reading left to right, the first match is set once and never changes. The last match is the most recent one seen. Two numbers are enough.

## Questions that lead there

1. Show `question`. Where does the character first appear, and where does it last appear?
2. How would you find both by hand, with a pen and paper? Show `every-match`, then step through it.
3. In what order do the positions go into the list? So where in the list are the first and the last?
4. Which entries of the list did the answer never use? How long could the list get?
5. Suppose you may keep only two numbers. At a match, how do you know whether it is the first one?
6. Can any later match change the first position? Can it change the last one?
7. Show `two-numbers`, then step through it. Before each match, ask which number will move.
8. What do the two numbers hold if the character never appears? Show `no-match`, then step through it.
9. What should we return then, and how does the code know?
10. What is the answer when the character appears exactly once?

## Traps

- **Setting the first position at every match.** Both numbers end on the last match. Let them run `example-1`: it gives 5 and 5.
- **Returning two -1s when nothing matches.** The question asks for an empty list. Let them run `example-2`.
- **Treating position 0 as "not found".** A check such as `first > 0` throws away a match at the start. Let them run `wide-gaps`.
- **Moving the last position only on later matches.** With one match, it is never set. Let them run `middle-only`.
- **Ignoring case.** Upper and lower case are different characters. Let them run `case-trap`.

## Prerequisites

- Looping over a string with the position of each character.
- Comparing two characters.
