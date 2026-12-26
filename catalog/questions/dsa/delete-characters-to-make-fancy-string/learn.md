## Pattern

One pass that builds the answer from left to right, choosing for each letter by a short look at the end of the answer. Each choice is final, so this is a greedy scan.

## Key insight

A new letter goes at the end of the answer. So it can only make three in a row with the last two letters kept. If both are equal to it, skip it. Otherwise add it.

## Questions that lead there

1. Show `question`. Which letters have to go here, and which may stay?
2. How would you fix the string by hand, one deletion at a time? Show `one-at-a-time`, then step through it.
3. Look at the grid. Which columns were filled twice?
4. After a deletion, can the letters before it have become wrong?
5. Say you build the answer in a new list instead. Where does each new letter go?
6. Which letters already there could it make three in a row with?
7. What do you do when both of them are equal to the new letter? And when only one is? Show `copy-across`, then step through it.
8. What happens to the fourth and fifth letters of a run of five? Show `long-run`, then step through it.
9. Could any answer keep more letters of that run?
10. What goes wrong if you look at only the last letter kept? Show `one-letter-check`, then step through it.
11. And if you look at the last three? Show `three-letter-check`, then step through it.

## Traps

- **Looking at one letter only.** This skips the second letter of a pair. Ask: "Is a pair of equal letters fancy?" Let them run `double-pairs`.
- **Looking at three letters.** This lets a third equal letter in. Ask: "How many equal letters are in the answer before your check first skips one?" Let them run `exact-triple`.
- **Looking back too soon.** Ask: "What are the last two letters kept when only one is kept?" In Python and Java, `single-char` and `two-same` fail when the length check is missing.

## Prerequisites

- Reading a string one letter at a time and building a list as you go.
- Reading an item counted from the end of a list, and checking first that the list is long enough.
