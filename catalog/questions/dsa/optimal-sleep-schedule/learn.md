## Pattern

Dynamic programming over nights and wake hours: keep the most good wake-ups for each hour, and move the counts on one night at a time.

## Key insight

Two plans that wake at the same hour on the same night have the same choices from then on. The one with more good wake-ups stays ahead, so one count for each hour is enough.

## Questions that lead there

1. Show `question`. After the first night, which hours can you wake at?
2. How would you find the best plan with no cleverness at all? Show `every-plan`, then step through it.
3. How many plans is that for 20 nights, and for 200?
4. Could you decide each night by itself, taking a good wake-up when there is one? Show `rule-of-thumb`, then step through it. What did the rule not see on the second night?
5. Look at the blue boxes at the end of `every-plan`. What do those four plans have in common after two nights?
6. Two of them have 0 and 1 good wake-ups so far. Show `same-hour` up to the last night. Can the plan with 0 ever end up ahead?
7. So what do you need to remember after each night? Now show the crossed-out plan.
8. Before the first night, which hours can a plan be at? What should the other hours hold?
9. A new night comes. What happens to the count at each hour? Show `hour-counts`, then step through it.
10. What if two hours lead to the same wake hour?

## Traps

- **Deciding one night at a time.** Ask: "Both choices look as good tonight. Do they lead to the same place tomorrow?" Let them run `greedy-tie-trap`.
- **Starting every hour at zero.** Ask: "Where can you be before the first night?" Let them run `example-3`.
- **Updating the counts in place.** Ask: "Could one night's sleep be used twice?" Let them run `example-3`, where a single night then gives four good wake-ups.
- **Overwriting a larger count.** Ask: "What was already at that hour?" Let them run `example-4`.
- **Forgetting to go round the day.** Ask: "What comes after the last hour?" Let them run `wrap-past-midnight`.

## Prerequisites

- Remainders, for counting round the day.
- Loops over a small array, and replacing it with a new one.
