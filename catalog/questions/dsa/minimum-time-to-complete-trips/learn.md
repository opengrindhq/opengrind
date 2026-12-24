## Pattern

Binary search on the answer: try a value, check whether it is enough, and rule out every value on one side of it.

## Key insight

A finished trip stays finished, so the count never drops as time grows. The minutes split once, into too early and enough, and one count in the middle settles a whole side.

## Questions that lead there

1. Show `question`. When does bus 0 finish its first trip, and its second? What about bus 1?
2. Stop the clock at minute 5. How many trips are finished? Show `one-minute`, then step through it.
3. A trip is still under way at minute 5. Does it count? So which way do you round?
4. With no cleverness at all, how would you find the least minute with enough trips? Show `each-minute`, then step through it.
5. How many minutes could that try, with one slow bus and ten million trips?
6. Let the clock run one more minute. Can the count go down?
7. So what do the counts look like across all the minutes? Show `never-drops`, one stage at a time.
8. You count at one minute and it is enough. Which minutes are settled? What if it is too early?
9. What is the smallest minute worth trying? Name a minute that is surely enough, using one bus only.
10. Which minute should you try first? Show `halve-minutes`, then step through it.
11. When `mid` is enough, why does `high` move onto `mid` and not below it?

## Traps

- **Letting the fastest bus make every trip.** Ask: "What is the other bus doing in those minutes?" Let them run `fastest-alone-trap`.
- **Asking for more trips than the target.** Ask whether reaching it exactly is enough. Let them run `strict-trap`.
- **Moving high below a mid that is enough.** Ask what happens if mid was the answer. Let them run `rising-times`, where the first try, minute 10, is the answer.
- **Keeping the time in 32 bits.** Ask how large the answer can get with one slow bus. Let them run `value-limits-one`.

## Prerequisites

- Integer division, and rounding down with it.
- Binary search on a sorted list.
