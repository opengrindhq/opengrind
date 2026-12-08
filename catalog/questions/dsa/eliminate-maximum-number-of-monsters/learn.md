## Pattern

Deadline scheduling: each item has a deadline, you can do one item per time slot, and the best order is the one that handles the earliest deadlines first.

## Key insight

Each monster has a deadline, the minute it reaches the city. Shots happen one per minute, starting at minute 0, so the shot number k must land before the k-th monster in deadline order arrives. Shoot the soonest arrival first, and stop at the first shot that is too late.

## Questions that lead there

1. How many minutes until each monster reaches the city?
2. If you can only shoot once a minute, which monster should you shoot first?
3. A monster that arrives partway through a minute: at which whole minute does it stop you?
4. If the monster at index 2 of your chosen order arrives at minute t, which shot must it beat, and at what minute does that shot land?
5. Which shot is the first one that cannot land in time?
6. Does the order in which the monsters are listed change the answer?

## Traps

- **Rounding the arrival down.** Ask: "If a monster reaches the city at minute 0.5, can you still shoot it at minute 0?" Let them run `half-minute`.
- **Shooting in list order.** Ask what happens when a later monster is closer. Let them run `listed-late`.

## Prerequisites

- Sorting a list of numbers.
- Integer division, and rounding a quotient up.
- Greedy choices: taking the most urgent item first, and why that is safe.
