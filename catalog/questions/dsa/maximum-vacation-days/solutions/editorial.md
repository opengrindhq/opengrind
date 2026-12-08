## Try every plan

Each week you either stay where you are or fly to a city with a direct flight. A plan is one choice per week, so trying every plan means checking every sequence of choices and keeping the best total. With `n` cities and `k` weeks that is up to n^k plans. It is correct, and it is the natural first idea, but with 100 cities and 100 weeks the count is far beyond the time limit. Even two cities joined both ways over 100 weeks gives 2^100 plans.

## Week by week

What you can do next week depends only on the city you are in, not on how you got there. So for each city, keep only the most vacation days you can have by the end of the current week while ending it there. To move to the next week, the total for each city comes from the best total among the cities you could have flown from this week, including staying put, plus that week's days in the new city. After the last week, the answer is the best total over all cities.

Each week looks at every pair of cities, so the work is O(k * n * n) time and O(n) space.

## Walkthrough

Take the first example: two cities joined both ways, with `days = [[2, 5, 0], [4, 1, 6]]`.

- Start in city 0 with nothing banked.
- Week 0: staying in city 0 gives 2, flying to city 1 gives 4. Best totals: city 0 is 2, city 1 is 4.
- Week 1: city 0 gets 9 by flying from city 1 (4 + 5), beating staying (2 + 5 = 7). City 1 gets 5 by staying (4 + 1), beating the flight from city 0 (2 + 1).
- Week 2: city 1 gets 15 by flying from city 0 (9 + 6), beating staying (5 + 6 = 11). City 0 gets 9 by staying.

The best total after the last week is 15, so the answer is 15.
