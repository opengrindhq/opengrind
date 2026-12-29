## Pattern

Try every subset when there are few of them. Each subset is a number, a bitmask, with one binary digit for each target.

## Key insight

Winning a target has one sensible price, Alice's arrows plus one. So only the set of targets Bob wins matters. With 12 targets there are 4,096 sets, few enough to price them all and keep the best that fits.

## Questions that lead there

1. Show `question`. Bob has 9 arrows. What decides who gets the points of a target?
2. Alice has 3 arrows on target 10. How many should Bob shoot there? Show `price`, one stage at a time.
3. Could it ever help Bob to put more than that price on a target? What about fewer?
4. What rule would you try first for choosing the targets? Show `highest-first`, then step through it. Before each step, ask whether Bob can still pay.
5. Which target would you give up, and what would you win with its arrows?
6. Why can't a rule that looks at one target at a time see that?
7. Each target is in the set or out. How many sets do two targets have? And three? Show `set-numbers`, one stage at a time.
8. So how many sets do twelve targets have? Is that too many to try?
9. For one set, which two sums do you need? Show `every-set`, then add a set at a time. Before each result, ask whether it becomes the new best.
10. The best set costs 8 arrows and Bob must shoot 9. Where can the last one go? Show `hand-out`.

## Traps

- **Taking the highest targets first.** Ask: "What else could those arrows win?" Let them run `greedy-trap`: target 11 alone gives 11 points, and targets 6 to 10 give 40.
- **Matching Alice instead of beating her.** A tie gives Bob nothing. Ask what happens with equal counts, then let them run `even-spread`.
- **Forgetting the spare arrows.** The score is right but the counts add up to too few. Let them run `huge-single-target`, where 99,990 arrows are left over.
- **Refusing a set that uses every arrow.** Comparing with "less than" instead of "at most" throws away the best set. Let them run `example-1`.
- **Stopping one target short.** Counting to 2,048 never tries target 11. Let them run `single-arrow`, where target 11 is the answer.

## Prerequisites

- Binary numbers, and reading one digit with a shift and an AND.
- Why n items have 2ⁿ subsets.
- Nested loops that keep the best result so far.
