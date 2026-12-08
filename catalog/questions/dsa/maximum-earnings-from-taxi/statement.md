A one-way road has points numbered from `1` to `n`. A taxi starts at point `1` and can only move toward point `n`.

Passengers are listed in `rides`, where `rides[i] = [start, end, tip]`. Passenger `i` wants to travel from point `start` to point `end` and pays a tip of `tip` dollars on top of the distance. Carrying them earns `end - start + tip` dollars.

The taxi can carry only one passenger at a time. It may drop a passenger at a point and pick up another passenger at that same point. The taxi does not have to carry every passenger.

Return the most money the taxi can earn.

## Constraints

- `1 <= n <= 10^5`
- `1 <= rides.length <= 3 * 10^4`
- `rides[i].length == 3`
- `1 <= start < end <= n`
- `1 <= tip <= 10^5`
