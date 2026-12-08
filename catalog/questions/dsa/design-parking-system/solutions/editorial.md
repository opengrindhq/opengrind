## Count the parked cars of each size on every call

Keep a list of the car types that have parked. On each `add_car`, count how many entries match the car's type. Park the car only if that count is below the number of spaces of that type.

This is correct, but each call scans the list, so it costs O(n) time for n parked cars, and the list takes O(n) space.

## One count of free spaces per size

The only thing that matters for a car is how many free spaces of its own size are left. Keep three numbers, one for each size, starting at the given counts. On `add_car`, look at the number for the car's type. If it is above zero, take one away and return `true`. Otherwise return `false` and leave everything as it is.

Walk through the first example, `ParkingSystem(2, 0, 1)`. The counts start at big 2, medium 0, small 1.

| Call | Type | Count for that type before | Result | Counts after |
|---|---|---|---|---|
| add_car | 1 | big 2 | true | big 1, medium 0, small 1 |
| add_car | 3 | small 1 | true | big 1, medium 0, small 0 |
| add_car | 3 | small 0 | false | unchanged |
| add_car | 2 | medium 0 | false | unchanged |

Each call is one lookup and at most one change: O(1) time and O(1) space.
