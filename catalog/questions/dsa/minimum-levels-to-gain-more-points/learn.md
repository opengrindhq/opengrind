## Pattern

Prefix sum in one variable: find the total once, then walk from the left with Alice's score so far.

## Key insight

Every level belongs to Alice or to Bob, so their two scores always add up to the same total. Once you know that total and Alice's score, one subtraction gives Bob's. His levels are never added up again.

## Questions that lead there

1. Show `question`. What does Alice score in this split, and what does Bob score? Could she win with fewer levels?
2. How would you find the fewest with no cleverness at all? Show `recount`, then step through it.
3. In row three the scores are equal. Is that enough for Alice?
4. How many additions could that be for 100,000 levels?
5. Compare one row with the next. How many levels changed hands?
6. Look down the two scores in the last step of `recount`. What do you notice about each pair? Why must that be so?
7. So if you know the total and Alice's score, how do you get Bob's? Show `walk`, then step through it.
8. Bob's score goes up when Alice takes a level she can't clear. Why?
9. What is the last split you may test? When do you return -1? Show `no-split`, then step through it.

## Traps

- **Letting a tie count.** Ask: "Does Alice have more points here, or just as many?" Let them run `trap-tie`.
- **Comparing Alice's score with zero.** Ask: "Can she win with a negative score?" Let them run `all-impossible`.
- **Adding up the marks 0 and 1 as they are.** A failed level costs a point; it isn't worth nothing. Let them run `block-lead`, where this returns 6.
- **Giving Alice every level.** Ask: "What has Bob played?" Let them run `late-lead`.
- **Halving the range to find the split.** Ask whether a win at one split means a win at the next. Let them run `mixed-twelve`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a total while you walk through a list.
- Subtracting a negative number.
