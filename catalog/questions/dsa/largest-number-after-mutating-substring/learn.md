## Pattern

Greedy: scan from the left, begin the run at the leftmost digit that grows, and end it before a digit that would drop.

## Key insight

The leftmost difference decides which number is larger. So the run begins at the leftmost digit that grows. A digit that stays the same costs nothing and keeps the run going, so a later digit can still grow. A digit that would drop loses at its own position, with everything before it already at its best, so the run ends before it.

## Questions that lead there

1. Show `question`. Read the table together: what does each digit of the number map to?
2. How would you find the answer with no cleverness at all, and how many runs would you try?
3. Two results have the same length. Which position decides which one is larger?
4. When you map a digit, what three things can happen to it?
5. So where should the run begin? Show `walk`, then step through it as far as the step where the brace appears.
6. What would a run that begins one position later lose?
7. Step `walk` once more. The digit after that one would drop. Is it ever worth taking in? Step to the end.
8. What should the run do at a digit that stays the same? Ask for a guess, then show `pause` and step through it.
9. Why not map every digit that grows? Show `gap`, then step through it.
10. What if no digit grows? Show `no-gain`, one row at a time.

## Traps

- **Ending the run at a digit that stays the same.** Ask: "What did mapping it cost you, and what is to its right?" Let them run `equal-digit-pause`.
- **Mapping every digit that grows.** Ask: "Are the digits you mapped all side by side?" Let them run `flat-table-five`.
- **Beginning at position 0 whatever it maps to.** Ask: "What does your first digit turn into?" Let them run `example-2`.
- **Mapping all the way to the last digit.** Ask: "Which digits after the run began would drop?" Let them run `example-2`.
- **Scanning past the end when no digit grows.** Ask: "Where does your scan stop on this number?" Let them run `example-3`.

## Prerequisites

- Strings and lists, and turning a digit character into a number and back.
- Comparing two numbers of the same length, digit by digit from the left.
