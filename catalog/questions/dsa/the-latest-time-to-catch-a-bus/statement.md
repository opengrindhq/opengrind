Buses leave a station at the times in `buses`, and passengers arrive at the times in `passengers`. All times are in whole minutes, and either list can be in any order.

Each bus has `capacity` seats. When a bus leaves, the people waiting get on in the order they arrived, until the bus is full or nobody is left. Someone who arrives at the exact minute a bus leaves can still get on it. Anyone without a seat waits for the next bus.

You want to catch a bus too. You queue like everyone else, so the people who arrived before you get on first. You can't arrive at the same minute as any passenger.

Return the latest minute you can arrive and still get a seat on some bus.

<figure data-figure="question"></figure>

## Constraints

- `1 <= buses.length, passengers.length, capacity <= 10^5`
- `2 <= buses[i], passengers[i] <= 10^9`
- Every value in `buses` is different, and every value in `passengers` is different.
