## Pattern

One pass over the list, looking up where each value first appeared.

## Key insight

For any later position, the best partner is the first copy of its value. Every other copy is closer. So one stored position per value is enough, and it never changes.

## Questions that lead there

1. Show `question`. Which two equal values are farthest apart here, and how do you work out the distance?
2. How would you find it with no cleverness at all? Show `scan-ahead`, then step through it.
3. How many pairs is that for 100,000 positions?
4. Compare the starts at positions 0 and 2. Both hold 1. Could the second one ever win?
5. Now stand at the last 1 and look back. Which earlier 1 gives the widest pair?
6. So what is the least you need to remember about each value as you walk?
7. Show `first-copy`, then step through it. What does one lookup settle when the value is new? And when it isn't?
8. When a value comes up again, should its entry in the table change?

## Traps

- **Measuring from the previous copy.** Ask: "You just saw a 1 again. If you update its position, what do you lose?" Let them run `consecutive-gap-trap`.
- **Counting positions instead of subtracting.** Ask: "How far is position 1 from position 0?" Let them run `two-equal`.
- **Following only the most common value.** Ask: "Does the value with the most copies always reach the farthest?" Let them run `mixed-typical`.

## Prerequisites

- Lists, and a single pass over them.
- Reading a dictionary or map by key, and what a lookup costs.
