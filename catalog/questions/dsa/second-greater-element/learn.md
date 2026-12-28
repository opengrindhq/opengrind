## Pattern

Keep the numbers that are still waiting on two stacks, one for each larger number they need. Each new number answers the second stack, then moves numbers over from the first.

## Key insight

A number waits twice: for its first larger number, then for its second. Both stacks keep the smallest value on top. So a new number checks from the top and stops at the first one that isn't smaller. The numbers it moves are all smaller than whoever is left on the second stack, so they go on top in the same order.

## Questions that lead there

1. Show `question`. What is the second larger number for the 20? Is it larger than the first one?
2. How would you find it for every number with no cleverness? How many looks is that for 100,000 numbers that only fall?
3. Could you find the next larger number, then ask that one for its own? Show `chain`, then step through it. What did the 20 miss?
4. Turn it round. When a new number arrives, which earlier numbers is it useful to?
5. What are the two different things an earlier number can be waiting for?
6. Several numbers wait for a first larger number. Can a later one be larger than an earlier one? So which should a new number check first?
7. When a number meets its first larger number, where does it go? Show `two-stacks` and step to the 60.
8. Step on to the first 45. A number is already on the second stack. Why can the 40 go on top of it?
9. Which stack should a new number check first, and why?
10. How many looks can one number cost? Show `few-looks`, step through it, and count each colour in one row and one column.

## Traps

- **Chaining the next larger number.** Ask: "Does the second one have to beat the first one?" Let them run `chain-trap`.
- **Moving numbers over upside down.** Ask which one should be on top after two numbers move together. Let them run `falling-with-bump`.
- **Moving before answering.** Ask whether one number can count as both the first and the second. Let them run `two-values`.
- **Counting an equal number as larger.** Let them run `all-zeros`.
- **Calling it quadratic.** There are loops inside a loop. Ask how many times one number can leave a stack in the whole run.

## Prerequisites

- Using a stack: push, pop and look at the top.
- Finding the next larger number to the right with one stack helps, but isn't needed.
