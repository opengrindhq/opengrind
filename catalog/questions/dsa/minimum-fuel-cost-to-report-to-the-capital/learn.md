## Pattern

Bottom-up tree DP: count what is below each edge, from the far ends of the tree toward the root.

## Key insight

Everyone below a road must cross it, whatever the plan. So each road needs that many people divided by the seats, rounded up, and the roads can be added up one by one.

## Questions that lead there

1. Show `question`. How many routes are there from city 3 to the capital? So which roads must its person cross?
2. How could you find out how many people cross each road, with no cleverness at all? Show `every-trip`, then step through it.
3. Three people cross a road and a car seats two. How many cars, and how many litres? Show `cars-for-count`, then step through it.
4. Could a plan ever use fewer cars on that road? And can people always change cars so that this many is enough?
5. How long do all those trips take on a straight line of 100,000 cities?
6. If you know how many people come out of cities 2 and 3, what is the count for city 4's road?
7. So which cities must be finished before city 4? What order gives you that?
8. Show `count-below`, then step through it. Before each step, ask for the people, the cars and the new fuel.

## Traps

- **Rounding down.** Ask: "One person is in a car with three seats. Does the car still have to drive?" Let them run `floor-trap`.
- **One car for each person.** Ask: "Two people are in the same city, and a car seats two. How many cars leave?" Let them run `one-car-per-rep-trap`.
- **Using a count too early.** Going from the highest city number down reaches city 4 before cities 2 and 3. Ask what its count is at that moment. Let them run `example-4`.
- **Recursion on a long line.** A recursive version makes one nested call for each city on the line, and Python stops it. Let them run `long-chain-one-seat`.

## Prerequisites

- Trees: root, parent and child.
- Breadth-first search from one node.
- Division that rounds up.
