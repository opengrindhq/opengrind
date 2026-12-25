## Pattern

One pass over a line of jobs, carrying a single number from each job to the next.

## Key insight

The dishes before this one matter only through the minute the last of them is ready. So each dish starts at the later of two minutes: when it was ordered, and when the cook is free.

## Questions that lead there

1. Show `question`. The first customer orders at 3 and the dish takes 3 minutes. When is it ready, and how long was the wait?
2. Could we average the cooking times? Show `ignore-the-line`, then step through it. What is wrong in the red minute?
3. How would you find when a dish starts with no cleverness at all? What does that repeat for every customer?
4. Of everything that happened before a customer, what does their dish need to know?
5. When does a dish start, if the cook is still busy? What if the cook is already free? Show `line-up-dishes`, then step through it.
6. How does the minute the cook is free change after each dish?
7. The cook is free from 7 and the next order comes at 9. When does that dish start? Show `cook-idle`, then step through it.
8. What if the waits don't divide evenly by the number of customers?

## Traps

- **Ignoring the line.** Ask: "Can the second dish start the minute it is ordered?" Let them run `queued-behind`.
- **Starting a dish before its order.** Adding up cooking times forgets the minutes when the cook has nothing to do. Let them run `spaced-out`.
- **Dividing as whole numbers.** Ask what the average is when the sum does not split evenly. Let them run `thirds-average`.
- **A sum too big for 32 bits.** Ask how much 100,000 waits can add up to. Let them run `large-burst`.

## Prerequisites

- Loops over a list of pairs.
- The larger of two numbers, and adding up a sum in a loop.
- Division that keeps the fraction.
