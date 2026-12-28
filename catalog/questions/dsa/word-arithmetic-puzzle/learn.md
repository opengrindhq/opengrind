## Pattern

Backtracking over the letters: give one letter a digit, go deeper, then undo it and try the next. Cut a branch as soon as the total can't get back to zero.

## Key insight

Each letter moves the words minus the result by a fixed weight for each unit of its digit. So the puzzle is one total that must end at zero. The letters still waiting can move it by at most 9 times their weights, signs ignored.

## Questions that lead there

1. Show `question`. What do the two rules about digits say? Which of these letters can't be 0?
2. How would you solve it with no cleverness at all? How many choices is that for ten letters?
3. In TOE + TOE = OWE, raise T by one and keep the rest. How much does the sum move? Does it matter what O is?
4. What does O do, since it's in the words and in the result? Show `weights`, then step through it.
5. Using the four weights, how would you write the whole puzzle on one line?
6. Say T is 1 and O is 2, so the total is 40. Only W and E are left. How far can they move it?
7. Now W is 3 and the total is 10. Can E alone fix that? What does this let you skip?
8. Show `search`, then step through it. Where does each number in the last column come from?
9. What must happen to digit 3 before W tries 4?
10. Why start with the heaviest letter and not the lightest?

## Traps

- **Letting a longer number start with 0.** Ask which digit Z must be if five copies of ZZ add up to ZZZ. Let them run `five-zz-no`.
- **Never letting a first letter be 0.** Ask what A must be when A plus B equals B. A one-letter word may be 0. Let them run `lone-zero`.
- **Letting two letters share a digit.** Ask which digits solve A plus A plus B equals A. Let them run `trap-repeat`.
- **Forgetting to free a digit.** Ask which digits are left for E if W's failed tries stay taken. Let them run `example-4`.
- **Adding up the reach with its signs.** Ask how far a letter with weight -80 can move the total. Let them run `example-4`.

## Prerequisites

- Recursion, and how a call returns to the one that made it.
- Place value: what a digit is worth in the ones, tens and hundreds column.
- A map from a letter to a number.
