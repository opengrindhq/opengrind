## Pattern

Greedy by local rule: work out what may follow each piece, then count how many pieces that rule lets in.

## Key insight

Every AA except the last needs a BB after it, and every BB except the first needs an AA before it. So they take turns, and the larger kind gets at most one extra piece. The AB pieces always fit.

## Questions that lead there

1. Show `question`. Put an AB right after an AA. What goes wrong?
2. Which pieces can follow an AA? Which can follow a BB, and which an AB?
3. What is the least you need to remember about the string to pick the next piece?
4. How would you find the longest string with no cleverness at all? Show `every-order`, then step through it.
5. In the order that got stuck, which piece was left over? When should it have gone in?
6. What does the string end in before an AB, and after it? So when is it safe to use them all?
7. What does a second AA cost you? Show `lay`, then step through it.
8. Now there are more BB than AA. Where is the one place a BB needs no AA before it? Show `bb-first`.
9. Could you get the length without laying a single piece? Show `count`, then step through it.
10. What changes when there are as many AA as BB? Show `count-equal`.

## Traps

- **Always adding the extra piece.** With equal counts there is none left. Let them run `one-of-each`, where that mistake returns 8, more than all the letters there are.
- **Saving the AB pieces for the end.** With more AA than BB the string ends in AA, and no AB fits after it. Let them run `example-1`.
- **Never adding the extra piece.** Ask whether one more of the bigger kind still fits at either end. Let them run `one-two-one`.
- **Using all the AA and BB.** Ask what goes between two AA pieces. Let them run `one-fifty-one`.
- **Returning the number of pieces.** Each one is two letters. Any test shows it.

## Prerequisites

- Reading and joining strings.
- Saying why a greedy step is safe, at least informally.
