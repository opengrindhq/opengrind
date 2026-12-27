## Pattern

Cheapest path with a time limit: dynamic programming over the minute and the city.

## Key insight

What can happen next depends on the city and the minute, and on nothing else. So two trips compete only when they reach the same city at the same minute, and then the cheaper one wins. Trips that arrive at different minutes are both kept.

## Questions that lead there

1. Show `question`. Which trip pays the least if there were no deadline? When does it arrive?
2. Suppose you find the fastest way to each city and add up its tolls. Show `fastest-only`, then step through it. Which trip was thrown away, and was it late?
3. Suppose you keep only the cheapest way to each city instead. In `question`, what is the cheapest way to city 3, and can it still reach city 4 in time?
4. Two trips are in the same city at the same minute. One has paid more. Can it ever end up cheaper?
5. Two trips are in the same city at different minutes. Can you drop one of them?
6. So what do you need to write down, and for which pairs? Show `table`, then step until the start's toll is written.
7. You are in a cell and drive a road of `t` minutes. Which row and column do you land in, and what do you add?
8. Step on. A cell is reached a second time at the same minute. What happens to the old total?
9. City 3 now has two totals. Which one leads to the answer, and why not the cheaper one?
10. Why is a row final by the time you read it?
11. Where in the table is the answer, and what if nothing is there?

## Traps

- **Following only the fastest way.** A slower trip can be in time and far cheaper. Let them run `trap-fastest-route`.
- **Keeping one cheapest total for each city.** The cheapest way in may leave no time to go on. Let them run `example-4`.
- **Never replacing a total.** A second trip can reach the same city at the same minute for less. Let them run `example-4`.
- **Reading only the last row.** A trip may arrive before the deadline. Let them run `example-1`.
- **Forgetting the start's toll.** City 0 is paid too. Let them run `two-cities-one-road`.
- **Driving past the deadline.** Ask what row a road lands in when it ends too late. Let them run `one-minute-short`.

## Prerequisites

- A graph as a list of roads for each city, with roads that run both ways.
- Filling a table where each cell is worked out from earlier ones.
- Why a shortest-path search finds the fastest way, and what it leaves out.
