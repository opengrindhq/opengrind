## Pattern

Counting. When order doesn't matter, reduce each word to its counts and compare what is left.

## Key insight

Swaps make positions irrelevant. An exchange hands a count to another letter and never makes a new count. So two things survive every move: the set of letters, and the list of counts once we forget who owns each one.

## Questions that lead there

1. Show `question`. If you may swap any two positions as often as you like, which facts about a word still matter?
2. Exchange every y with every z in `xyyz`. How many of each letter are there before, and after?
3. Show `exchange`, then step through it. What changed about the rows, and what didn't?
4. Can either move bring in a letter the word doesn't have?
5. So what must be the same in both words? How would you compare the counts when you don't care which letter owns each one? Show `compare`, then step through it.
6. The two checks pass. How would you use the moves to turn one word into the other?
7. Can the counts match while the letters don't? Show `letters-differ`.
8. Can the letters match while the counts don't? Show `counts-differ`.

## Traps

- **Matching letters without matching counts.** Ask: "How many a's does each word have?" Let them run `same-letters-different-counts`.
- **Matching counts without matching letters.** Ask: "Which letters does each word contain?" Let them run `same-counts-different-letters`.
- **Matching each letter's own count.** That allows swaps only. Ask: "What does exchanging two letters do to their counts?" Let them run `counts-swap-letters`.

## Prerequisites

- Counting letters with a map or an array of 26 slots.
- Sets and multisets.
- Sorting a short list.
