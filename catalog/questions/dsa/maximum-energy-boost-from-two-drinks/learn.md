## Pattern

Dynamic programming over the hours, with the last drink as the state: one best total for each drink.

## Key insight

The drink before this one was the same drink one hour back, or the other drink two hours back. Keep a best total for each drink, and each hour needs only those two lookups.

## Questions that lead there

1. Show `question`. If you drink A in hour 1, what are your choices for hours 2 and 3?
2. Say the last hour uses A. Which drink came before it, and in which hour?
3. Could it ever help to rest for longer than a switch needs? Remember that every boost is at least 1.
4. So how would you work out the best total for a last hour on A? Show `plans`, then step through it.
5. Which boxes in `plans` were worked out twice? What happens to that with 30 hours?
6. How many different boxes are there for each hour?
7. Would one best total for each hour be enough? Show `lost-hour`, then step through it. What went wrong in the red box?
8. So what do we keep for each hour, and which two earlier totals does each one read? Show `totals`, then step through it.
9. In `totals`, why does hour 3 build B on A's total and not on its own?
10. Why is the answer one of the last two totals, and not one from an earlier hour?

## Traps

- **Switching with no lost hour.** Ask: "You drank A an hour ago. Can you gain from B now?" Let them run `no-cleanse-trap`: it gives 10, not 9.
- **Comparing only the two drinks' full sums.** Ask whether one switch could beat both. Let them run `example-3`: the better sum is 12, and the answer is 20.
- **Allowing only one switch.** Ask what happens when A is strong at both ends and B in the middle. Let them run `example-4`: one switch at most gives 23, not 26.
- **Always moving to the stronger drink.** Ask what each move costs. Let them run `sawtooth-plan`: chasing the stronger drink gives 10, and staying put gives 33.
- **Totals in a 32-bit integer.** In C++ or Java, ask how large the answer can get. Let them run `large-full-plan`, where it is 10 billion.

## Prerequisites

- Arrays and a single pass over them.
- Recursion, and why it can repeat work.
