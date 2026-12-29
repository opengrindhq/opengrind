## Pattern

A greedy walk that a single division replaces: find the gap, then count the pieces of size `limit` that cover it, rounding up.

## Key insight

Only the array's sum matters. Each new value closes at most `limit` of the gap between the sum and the goal, so the answer is the gap divided by the limit, with any leftover counted as one more value.

## Questions that lead there

1. Show `question`. What does the array add up to? How far is that from 9?
2. Would the answer change if the array were in another order, or were just the number 2?
3. How far can one new value move the sum? Which value would you append first, and why?
4. Could a smaller first value ever save you one later? Show `walk`, then step through it.
5. Why is the last value a 1 and not a 3? Does it still count?
6. How many times does that loop run when the limit is 1 and the goal is a billion?
7. Which of the appended values were full size? So what do you really have to count?
8. Show `rows` at its start. Each row is one new value. How will 7 boxes fill the rows?
9. What does 7 // 3 give, and which row did it miss? Step through the rest of `rows`.
10. Could two values ever cover a gap of 7 with a limit of 3?
11. What if the gap fills its rows exactly? Predict it, then step through `no-remainder`.
12. What changes when the goal is below the sum?

## Traps

- **Dropping the leftover.** Ask: "The gap is 2 and one value can cover 3. How many values is that?" Let them run `remainder-needs-one`.
- **Adding one after dividing, every time.** Ask: "The gap is 6 and the limit is 2. How many values, and what does this version say?" Let them run `exact-multiple`.
- **Forgetting that the goal can be below the sum.** Ask: "The sum is 6 and the goal is -1. What is the gap?" Let them run `example-1`.
- **Keeping the sum in 32 bits.** Ask: "What do a hundred thousand values of a million add up to?" In C++ and Java, let them run `large-all-at-limit`.
- **Appending one value at a time.** Ask: "How many passes is that for a limit of 1 and a goal of a billion?" Let them run `huge-goal`.

## Prerequisites

- Adding up an array in one pass.
- Absolute value, and whole-number division with a remainder.
