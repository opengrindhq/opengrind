## Pattern

Arithmetic on a number stored digit by digit, where the carry moves against the links. Turn the links, do the sum, turn them back.

## Key insight

A digit is final only when the carry from its right is known. So the work starts at the ones digit, the last node. Turning the links makes that node the first one, and then each link leads to the node that needs the carry next.

## Questions that lead there

1. Show `question`. Which node holds the ones digit?
2. Double 746 on paper. Which digit do you start with, and why?
3. 6 doubles to 12. What stays in that place, and where does the rest go?
4. The links lead only forward. How could you get at the digits from the back? Show `copy-then-double`, then step through it.
5. After the 7 is doubled, what is still left over? Where does it go?
6. How much extra memory did the copy take?
7. Show `which-way` up to the carries. Which way do the links lead, and which way do the carries go?
8. What could you change so both go the same way? Now show the links turned.
9. On the turned list, where does a last carry belong? Show `turned-walk`, then step through it.
10. Why must the links be turned back before we return?

## Traps

- **Dropping the last carry.** Ask: "Is anything left over after the first digit of the number?" Let them run `single-five`.
- **Doubling each digit alone.** Ask: "Where does the ten in 12 go?" Let them run `four-six`.
- **Returning the turned list.** Ask: "Which digit does your answer start with?" Let them run `four-six`.
- **Putting the last carry in front of the turned list.** Ask: "Which end of the turned list holds the biggest place?" Let them run `single-five`.
- **Turning the list into one integer.** In a language with fixed-size integers, ask how many digits one can hold. Let them run `nines-long`.

## Prerequisites

- Walking a linked list, and turning its links round in one walk.
- Carrying a ten when adding on paper.
