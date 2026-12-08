## Compare each car with every car in front

Two facts make the problem simple. A car can't pass the car in front, so a car behind can never reach the destination before the car in front of it. And the time a car takes alone is its distance to go divided by its speed.

So a car's real arrival is the latest of its own time and the arrival of every car in front. A car starts a new fleet exactly when its own time is later than all of them. A car whose time is equal to or earlier than some car in front joins that fleet.

Try each car against every car in front of it. That is right, but with up to 100,000 cars it checks about 5 × 10^9 pairs: O(n²) time.

## Sort by position, and track the latest arrival

Walk the cars from the front to the back. Keep the latest arrival seen so far. The latest arrival is always the arrival of the fleet the current car would join, because every car in front has already been folded into a fleet with that arrival.

For each car, if its own arrival is strictly later than the latest so far, it starts a new fleet, and it becomes the latest. Otherwise it joins the latest fleet, and the latest stays the same.

Arrivals are fractions: distance over speed. Compare two of them by cross-multiplying, so that `d1 / s1 > d2 / s2` becomes `d1 × s2 > d2 × s1`. Whole numbers keep the comparison exact. Each product can reach 10^12, so use 64-bit integers.

Walk through example 1, `target = 10`, `position = [0, 4, 7]`, `speed = [3, 1, 2]`, from the front:

| Car at | Distance to go | Speed | Time alone | Latest so far | New fleet? |
|---|---|---|---|---|---|
| 7 | 3 | 2 | 1.5 | none | yes, fleet 1 |
| 4 | 6 | 1 | 6 | 1.5 | yes, fleet 2 |
| 0 | 10 | 3 | 3.33 | 6 | no, it joins fleet 2 |

The answer is 2.

Sorting costs O(n log n), and the walk costs O(n), so the total is O(n log n) time and O(n) space.
