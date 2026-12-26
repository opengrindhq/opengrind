## Pattern

Read an array once and keep two numbers as you go: the smallest so far and the largest so far. Add them at the end.

## Key insight

A number between the smallest and the largest so far can be neither, whatever comes later. So we can forget it. Two kept numbers are enough, and one pass finds both.

## Questions that lead there

1. Show `question`. Which two numbers make up the answer? Did their places in the array help you find them?
2. How could we bring those two to places we know? Show `sorted`, then step through it.
3. Look at the crossed numbers. What did the sort do for them, and did we need it?
4. Show `band` at its first step. Only one number is read. Why is it both the smallest and the largest so far?
5. Step to 1. Which line moves, and why does the other one stay?
6. Step to 9. Why is 4 crossed out, and could a later number ever bring it back?
7. Step to 2. What happens to a number inside the band?
8. Could one number move both lines after the first?
9. What does this pass cost in time, and in space?
10. Show `band-from-zero`, then step through it. Which line is stuck, and at what number?

## Traps

- **Starting at zero.** Ask which number the largest would be if every number were below zero. Let them run `all-negative`. Then ask about an array with only positive numbers, and run `rising`.
- **Leaving out the first number.** Ask which numbers their search for the smallest looks at. Let them run `min-first-trap`.
- **Starting at infinity but keeping the else.** Ask what the largest is after the first number. Let them run `falling`, or `example-3` with its one number.

## Prerequisites

- Reading an array in a loop.
- Comparing two numbers and keeping the smaller or the larger.
