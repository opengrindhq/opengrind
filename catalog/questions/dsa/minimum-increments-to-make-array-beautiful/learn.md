## Pattern

Dynamic programming along a list, where each place builds on the cheapest of the few places just before it.

## Key insight

Count only the numbers we rely on to reach `k`, the picks. Every run of three needs one, so the pick before place `i` is one, two or three places back. Three earlier totals are all a place needs.

## Questions that lead there

1. Show `question`. Which run falls short, and what is the least that would fix it?
2. Is there ever a reason to raise a number past `k`, or to raise it part of the way?
3. So what does it cost to rely on a number? What if it is `k` or more already?
4. Why not fix each run as you meet it? Show `raise-as-you-go`, then step through it. Which single raise would have done?
5. Show `widest-gap` up to the free picks. Is every run covered?
6. Show the rest. How many places can sit between one pick and the next?
7. Suppose we pick place `i`. Where can the pick before it be?
8. What would we want to know about each of those places? Show `three-back`, then step through it.
9. Why do the first three places need no earlier pick?
10. Where must the last pick be, and so where do we read the answer?

## Traps

- **Raising the tallest number of each run in turn.** Ask: "How many runs does this raise help?" Let them run `five-zeros`: it pays 3 where 1 is enough.
- **Building on any earlier total.** Ask what lies between the two picks. Let them run `falling`: it returns 4, but the answer is 5.
- **Looking only two places back.** Ask whether two unpicked places in a row break a run. Let them run `big-ends`: it pays for two raises where one is enough.
- **Taking the smallest of all the totals as the answer.** Ask which pick covers the last run. Let them run `zero-middle`: it returns 0, but the answer is 5.
- **Letting the first four places start with no earlier pick.** Ask which run lies before the fourth place. Let them run `short-ramp`: it returns 0, but the answer is 1.
- **Letting a tall number have a negative cost.** Let them run `mixed-eight`: the total drops below 0.

## Prerequisites

- Arrays and a single pass over them.
- Keeping an answer for each place and reusing it, as in climbing stairs.
