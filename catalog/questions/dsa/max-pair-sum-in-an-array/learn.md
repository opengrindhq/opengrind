## Pattern

Group the numbers by their largest digit, and keep only the biggest number of each group.

## Key insight

A new number needs only one partner: the biggest earlier number with the same largest digit. Every smaller one gives a smaller sum.

## Questions that lead there

1. Show `question`. What is the largest digit of each number here?
2. Which two of these numbers may be added, and why?
3. How would you work out a number's largest digit in code?
4. How would you find the best pair with no cleverness at all? Show `every-pair`, then step through it.
5. Look at 41 and 62. Why doesn't their sum count, though it is the biggest?
6. In that grid, 14 + 40 and 41 + 40 are both allowed. Did we need both sums? Why not?
7. So when you read a number, which one earlier number do you want?
8. How many different largest digits are there? What would you keep for each one?
9. Show `one-slot-per-digit`, then step through it. Before each step, ask what will be added and which number stays in the slot.
10. How do you know the best pair can't be missed?

## Traps

- **Comparing only neighbours.** Ask whether the two numbers have to sit side by side. Let them run `not-adjacent`.
- **Keeping the latest number, not the biggest.** Ask which number a later partner would want. Let them run `example-3`.
- **Adding to an empty slot.** The first number with a digit has no partner yet. Let them run `no-shared-digit`.
- **Starting the best sum at zero.** Ask what comes back when nothing can pair. Let them run `doubled-digits`.
- **Using the first digit in place of the largest.** Let them run `example-1`, where 14 and 41 should pair.

## Prerequisites

- Arrays and a single pass over them.
- Reading a number's digits with remainder and division by ten.
