## Pattern

A greedy pass from left to right, with a count of the opening brackets that still wait for their pair.

## Key insight

Read the string in pieces: an opening bracket, two closing ones side by side, or a closing one alone. What a piece costs depends only on whether an opening bracket is waiting.

## Questions that lead there

1. Show `question`. Which closing brackets here already have a second one beside them?
2. What are the two ways a closing bracket can break the rule?
3. Fix the first break you meet, then read again from the start. Show `rescan`, then step through it.
4. Look at the grey brackets in `rescan`. Did a fix ever change anything to its left? So what work is wasted?
5. Say you don't start again. What do you need to remember about the brackets already read?
6. Two closing brackets arrive side by side. What do they cost if an opening bracket waits, and if none does?
7. A closing bracket arrives alone. What does it cost in each of those two cases?
8. Show `one-pass`, then step through it. Ask for the cost of each piece before showing it.
9. The string is over. What does each opening bracket still waiting cost?
10. Why can't a cleverer choice need fewer insertions?

## Traps

- **Comparing the totals.** Ask whether a closing bracket can use an opening one that comes later. Let them run `count-trap`.
- **Treating one closing bracket as a full match.** Ask what still has to stand beside it. Let them run `single-close-trap`.
- **Charging one for a closing bracket alone when nothing waits.** Ask what is missing on each side of it. Let them run `lone-close`.
- **Charging one, not two, for each bracket still waiting at the end.** Let them run `all-open`.
- **Reading past the end when looking for the second closing bracket.** In Python and Java this stops with an error. Let them run `lone-close`.

## Prerequisites

- Strings and a single pass over them.
- Matching ordinary round brackets, where one closing bracket is enough.
