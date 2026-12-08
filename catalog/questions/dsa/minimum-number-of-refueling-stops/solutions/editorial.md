## Try every set of stations, smallest first

A plan is a choice of stations to refuel at. For each number of stops, from zero upwards, try every set of stations of that size in road order. Simulate the trip with the set: at each stop, check that the car can reach the next station, and at the end check that it can reach the target. The first set that works gives the answer, or `-1` if none does.

This is correct, but there are 2 to the power `n` sets, and `n` can be 500. It is only useful to check the idea on small examples. The time is O(2^n · n) and the space is O(n).

## Track the furthest point for each number of stops

Keep an array `reach`, where `reach[j]` is the furthest mile the car can get to after `j` refuels. Start with the start fuel in `reach[0]`. For each station in order, every count `j` that can reach that station (`reach[j]` is at least its position) can take its fuel, giving a count `j + 1` that goes at least as far as `reach[j] + fuel`. Walk the counts from high to low so a station is never used twice. At the end, the answer is the smallest `j` with `reach[j]` at least the target.

This runs in O(n²) time and O(n) space. At 500 stations that is quick, so it is a valid answer.

## Drive on until stuck, then take the biggest station passed

Let `reach` be the furthest mile the car can get to on its fuel. Walk the stations in order, and at the destination too. Before a station is passed, the car must have `reach` at least its position. If not, take the biggest fuel from the stations already passed, add it to `reach`, and count one stop. If there is none, the trip is impossible. Then add the current station's fuel to the heap.

Walk through `target = 30`, `start_fuel = 10`, and stations at 10 (15 liters) and 20 (15 liters).

| Point | Position | Reach before | Action | Reach after | Stops |
|---|---|---|---|---|---|
| Station 1 | 10 | 10 | reachable, store 15 | 10 | 0 |
| Station 2 | 20 | 10 | stuck, take 15 | 25 | 1 |
| Destination | 30 | 25 | stuck, take 15 | 40 | 2 |

The answer is 2. Each station is pushed once and popped at most once, so the time is O(n log n) and the space is O(n).

## Two wrong turns

Taking the oldest passed station can cost an extra stop when an earlier station is small and a later one is big. Treating a station reached with no fuel left as stuck is wrong, because the rules let the car refuel there.
