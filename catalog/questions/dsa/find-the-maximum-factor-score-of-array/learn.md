## Pattern

Leave one out. The list without one number is a front part and a back part, and a value that can be joined from two parts needs one walk from each end.

## Key insight

The GCD of everything but `nums[i]` is the GCD of two values: the GCD of the numbers before i and the GCD of the numbers after i. The LCM joins the same way. Storing the front values and carrying the back ones scores each choice with one join, not a fresh walk.

## Questions that lead there

1. Show `question`. What are the GCD and the LCM of the whole list, and what does it score?
2. When one number leaves, which way can the LCM move? Which way can the GCD move, as long as a number is left?
3. How many choices are there, counting the one that drops nothing?
4. How do you take one more number into a running GCD and a running LCM? What should each start at?
5. Show `every-choice`, then step through it. Why does dropping the 5 beat keeping everything?
6. Look at two rows next to each other. Which numbers do they share, and was any of that work reused?
7. Split a row at its dropped number. If you know the GCD of each part, what is the GCD of both together?
8. Show `two-sides`, then step through the first walk. What does each stored box hold, and is the number at its own position in it?
9. Step through the second walk. What does the side after the last number hold, and why does joining with it change nothing?

## Traps

- **Always dropping a number.** Ask: "What if the list is already at its best?" Let them run `keep-all-wins`.
- **Trying only the two ends.** Ask: "Which number holds this list back, and where does it sit?" Let them run `middle-drop`.
- **Starting the GCD of an empty side at 1.** Ask: "What is the GCD of 1 and any number? What start would change nothing?" Let them run `two-coprime`.
- **Taking the dropped number in before scoring.** Ask: "When you score position i, is nums[i] already in the part after it?" Let them run `middle-drop`.
- **Starting the LCM at 0.** Ask: "What is 0 times anything?" Let them run `example-1`.

## Prerequisites

- The greatest common divisor of two numbers, and a way to compute it.
- The least common multiple of two numbers as `a / gcd(a, b) × b`.
- Walking a list while keeping a running value.
