## Pattern

Greedy: one scan from the left for a position to raise, and one from the right if there is none.

## Key insight

The swap must bring an even digit to the end, so the last digit lands where that even digit stood. If it is larger than the even digit, that position goes up; if not, it goes down. Raise the earliest position you can. If you can raise none, lower the rightmost one.

## Questions that lead there

1. Show `question`. Which digit decides whether a number is even? So which position must be part of the swap?
2. How would you find the answer with no cleverness at all? What does that cost for 100,000 digits?
3. An even digit goes to the end. Which digit takes its place? Which of those two moves counts more?
4. Two even digits could move. At which position do the two results first differ? What does each result hold there?
5. When does the last digit make a position go up? Show `raise`, then step through it.
6. The scan stopped before it read the 2. Why can't the 2 give a larger number?
7. What if every even digit is larger than the last digit? Show `lower`, then step to the end of the first scan.
8. Every swap now lowers the number. Which position would you rather lower, and from which end do you find it? Step to the end.
9. What about moving the largest even digit? Show `largest-even`, then step through it.
10. What do you return when neither scan finds an even digit?

## Traps

- **Moving the largest even digit.** Ask which digit lands at the front. Let them run `largest-even-trap`.
- **Taking the first even digit without comparing it.** Ask whether the last digit raises that position. Let them run `small-even-earlier`.
- **Always taking the rightmost even digit.** Ask what an earlier swap would do to its position. Let them run `example-1`.
- **Taking the smallest even digit, at its rightmost copy.** Ask which copy changes the earlier position. Let them run `zero-gap`.
- **Forgetting that there may be no even digit.** Ask what the code swaps then. Let them run `odd-run`.

## Prerequisites

- A number is even when its last digit is even.
- Two numbers of the same length: the first position that differs decides which is larger.
- Scanning a string from either end.
