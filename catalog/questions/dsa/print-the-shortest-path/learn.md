## Pattern

The quickest route between two points when every road adds time: Dijkstra's algorithm, with a note of where each best time came from so the route can be printed.

## Key insight

The smallest time still waiting is final. Any other way into that town passes through a waiting town, whose time is the same or more, and every road adds hours. So finish that town, try its roads, and whenever a time falls, note the town it came from. Reading those notes from the end gives the route.

## Questions that lead there

1. Show `question`. Which route from town 1 to town 5 looks quickest? How many roads does it have?
2. When may you write a time for a town, and when may you change it?
3. Show `every-road` and step through it. Why do towns 3 and 5 each get two times?
4. One pass was enough here. Why might another list need more, and why are `n - 1` passes always enough? How many tries is that for 10,000 towns and 20,000 roads?
5. Could we try each town's roads only once? Show `fewest`. What goes wrong when towns are taken in the order they are found?
6. Of all the times still waiting, which one can never fall? Why?
7. Show `finish`. Step until town 5 gets 7. Is that final?
8. Step on. When 4 beats 7, what two things change in the table? What should happen to the old 7?
9. Show `one-way`. The start's list is empty. Which lists should each road go into?
10. The search tells you the hours. Show `walk-back` at its start. How would you read the route from this table?

## Traps

- **Counting roads instead of hours.** Ask: "Is the route with the fewest roads always the quickest?" Let them run `fewest-roads-not-quickest`.
- **Reading roads one way.** Ask: "Can you drive a road against the way it is written?" Let them run `roads-listed-backwards`.
- **Lowering a time but keeping the old town it came from.** Ask what route `example-1` would print if town 5 still pointed to town 2: 1, 2, 5, which takes 7 hours, not 4.
- **Walking back when there is no route.** Ask what town 4 came from in `example-2`. Check for a blank time first, and return `[-1]`.

## Prerequisites

- A graph stored as a list of roads for each town.
- A min-heap: putting an item in, and taking the smallest out.
- Breadth-first search, which is the same idea when every road takes the same time.
