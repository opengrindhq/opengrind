## Pattern

Sort the positions by a rule, then walk them once with a running total.

## Key insight

The next process waits for the same bursts as the one before it, plus one more. So one clock, moved forward by each burst, gives every waiting time.

## Questions that lead there

1. Show `question`. Which process runs first, and how long does it wait?
2. Two of these processes have the same priority. Which of them goes first?
3. How would you get the whole running order at once?
4. If you sort only the priorities, how do you know which process each one belongs to? Show `running-order`, then step through it.
5. Now take any process in that order. What exactly is it waiting for?
6. Suppose you add up the bursts ahead of every process from scratch. What gets added again and again?
7. What one number could you carry along instead? Show `timetable`, then step through it. At each step, ask for the wait before the row fills.
8. When do you read the clock for the waiting time, and when for the turnaround time?
9. The walk follows the running order. Why do the answers still come out in input order?
10. What if you sort from low to high and reverse the list? Show `flipped-tie`, then step through it.

## Traps

- **Running the lowest priority first.** Here a larger number means a higher priority. Ask which process of `example-1` should wait 0, then let them run it.
- **Reversing a sorted list.** The ties are reversed too. Let them run `tie-two` and say who should go first.
- **Filling the answers in running order.** Adding each result to the end of a list loses the position. Let them run `example-1` and ask whose wait comes first in the answer.
- **Moving the clock too early.** If the burst is added before the wait is read, even a lone process seems to wait. Let them run `example-3`.
- **Trusting the sort with ties.** Some languages' sorts may reorder equal items. Ask what in their comparison settles a tie.

## Prerequisites

- Arrays, and sorting with a custom comparison.
- Keeping a running total in a loop.
