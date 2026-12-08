A car park operator keeps one row for each parking stay in `parking_stays`. `plate` is the vehicle registration, and one car can have many stays. `lot` is the name of the car park used, and one car can use several lots. `entered_at` and `left_at` are the times the car came in and went out, as text such as '2026-03-02 08:00:00'. `fee_paid` is the pounds paid for that stay, and it can be 0. No column is ever NULL, and `left_at` is always later than `entered_at`.

The parked time of a stay is the time between `entered_at` and `left_at`, measured in minutes and rounded to the nearest whole minute. A stay does not have to be a whole number of hours. A stay that is exactly half a minute over a whole minute rounds up. Every stay lasts at least one minute.

For each `plate` that has at least one stay, return one row with:

- `total_fee`: the sum of `fee_paid` over all its stays, rounded to 2 decimals.
- `fee_per_hour`: the exact total of `fee_paid` divided by the total parked hours of all its stays. The total parked hours is the total parked minutes divided by 60. Do not round before the division. Round the result to 2 decimals.
- `busiest_lot`: the lot where that car spent the most parked minutes, added up over all its stays in that lot. If two or more lots tie on that total, give the one whose name comes first in plain text order, so 'Ash' comes before 'Brook'.

## Output

Four columns: `plate`, `total_fee`, `fee_per_hour`, `busiest_lot`. One row for each plate, in ascending plain text order of `plate`. Each plate appears once.
