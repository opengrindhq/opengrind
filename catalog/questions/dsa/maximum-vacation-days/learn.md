## Pattern

Work week by week, keeping the best total for each city you could be in at the end of the week.

## Key insight

What you can do next week depends only on the city you are in, not on how you got there. So for each city, only the best total so far matters. Move that table forward one week at a time.

## Questions that lead there

1. How many plans are there if every week you can fly to any city or stay? Is checking them all practical?
2. Once a week is over, what do you need to know about the past to choose the next week?
3. For one city, if two different routes reach it in the same week, which one can you forget?
4. How many cities can you come from in each week, and how much work is one week?
5. After the last week, which numbers do you need to look at?

## Traps

- **Taking the best city this week.** Ask: "What does a city with many days this week lead to next week?" Let them run `greedy-trap`.
- **Forgetting to stay.** Ask: "Can you spend another week in the city you are already in?" Let them run `stay-put-best`.
- **Cities you cannot reach.** Ask: "Can every city be reached from city 0?" Let them run `unreachable-city`.

## Prerequisites

- Nested loops over cities and weeks.
- Keeping a table of the best value for each state.
