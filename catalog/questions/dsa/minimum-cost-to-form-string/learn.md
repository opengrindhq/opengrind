## Pattern

Covering a string from left to right at the least cost, where each answer is built from the answers for shorter beginnings of the string.

## Key insight

Some part ends exactly at the last letter. The cover before it only has to leave no gap, so it may stop anywhere from that part's start up to the letter before its end. The least cost for the first `end` letters is the part's cost plus the cheapest of those shorter answers. Fill the answers from the front, starting with 0 for no letters.

## Questions that lead there

1. Show `question`. May two parts lie over the same letter? Can a part be placed twice?
2. Why is it hard to pick parts one at a time by price?
3. In any cover, where must some part end?
4. Take that last part away. What question is left about the letters before it?
5. Show `glue`, then step through it. Which box does the last part ask, and why does the rule give up?
6. Where else could the cover before `bcd` stop without leaving a gap?
7. So which boxes may a part follow, and which of them do you want?
8. Show `boxes`, then step through it. At `rea`, why box 2 and not box 1? At `ead`, why box 2 and not box 4?
9. What should a box say when nothing covers its letters, and why not 0?
10. What does one box cost to work out, and how many are there?

## Traps

- **Gluing parts end to end.** Ask: "Must the cover before this part stop exactly where it starts?" Let them run `overlap-needed`, where gluing returns -1 and the answer is 2.
- **Taking the part that reaches farthest.** Ask: "What does the long part cost next to three short ones?" Let them run `example-4`, where that rule pays 9 and the answer is 6.
- **Starting the boxes at 0.** Ask: "What does 0 claim about letters nobody has covered?" Let them run `gap-in-cover`, where the answer is -1 but this returns 0.
- **Keeping the last part tried, not the cheapest.** Ask: "Two parts end here. Which total stays in the box?" Let them run `rising-letters`, where this returns 9 and the answer is 7.
- **Letting a part follow a box before its start.** Ask: "Which letter would nobody cover?" Let them run `middle-cover`, where one box too far back returns 5 and the answer is 8.

## Prerequisites

- Positions and slices in a string.
- Keeping answers to smaller questions in a list and reading them back.
- Finding the smallest value in a short range.
