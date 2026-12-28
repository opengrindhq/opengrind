## Pattern

Prefix maximum and suffix minimum: two walks store one number for each side of every index, so a check against the whole array becomes two comparisons.

## Key insight

A value beats everything before it when it beats the largest value before it. It is below everything after it when it is below the smallest value after it.

## Questions that lead there

1. Show `question`. Which indexes get a score, and what would index 4 need to score 2?
2. How would you score one index by following the rule word for word? Show `every-bar`, then step through it.
3. For 100,000 values that only rise, how many values does that read?
4. At index 4, the blue bars are 2, 5, 3 and 4. Which one of them is enough to check?
5. Which orange bar is enough on the other side?
6. How could one walk give you the largest value before every index? Show `walk-right`, then step through it.
7. When do you write the number down: before or after taking in the value at this index?
8. What changes for the smallest value after each index? Show `walk-left`.
9. With both rows filled, what does one score cost? Show `step-up`, then step through it.
10. At index 3 the first comparison fails. Why does it still score 1?

## Traps

- **Taking the value in before writing the box.** The value is then compared with itself and never scores 2. Ask what is in the box for index 1. Let them run `three-rising`.
- **Letting ties count.** Ask: "Does a value beat one equal to it?" Let them run `tie-at-start`.
- **Trying the neighbour rule first.** A value that deserves 2 also fits between its neighbours, so it is scored 1. Let them run `plain-rise-six`.
- **Adding both scores.** An index that scores 2 must not get the 1 as well. Let them run `value-limits-ends`.
- **Checking only the left side.** The value may beat everything before it and still have a smaller one after it. Let them run `dip-then-peak`.
- **Dropping the score of 1.** An index that fails the first rule can still sit between its neighbours. Let them run `one-bump`.

## Prerequisites

- Arrays, and a single pass that carries the largest value so far.
- Walking an array from the right.
