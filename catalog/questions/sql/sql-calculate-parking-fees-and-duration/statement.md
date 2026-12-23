Each row of `parking_stays` is one stay in a car park. `plate` is the car's registration, and one car can have many stays. `lot` is the name of the car park, and one car can use several lots. `entered_at` and `left_at` are the times the car came in and went out, as text in the form 'YYYY-MM-DD HH:MM:SS'. `fee_paid` is what was paid for the stay, in pounds, and can be 0. No column is ever NULL.

The parked time of a stay is the time from `entered_at` to `left_at` in minutes, rounded to the nearest whole minute. Every stay lasts at least one minute, and none ends exactly on a half minute. A stay can last part of an hour, and it can cross midnight.

For each car, find:

- `total_fee`: the sum of `fee_paid` over its stays, rounded to 2 decimals.
- `fee_per_hour`: the sum of `fee_paid` divided by the car's parked hours, rounded to 2 decimals. The parked hours are its total parked minutes divided by 60. Round only the result.
- `busiest_lot`: the lot where the car has the most parked minutes, added up over its stays there. If lots tie, take the name that comes first in plain text order: 'Ash' before 'Brook'.

## Output

Four columns: `plate`, `total_fee`, `fee_per_hour`, `busiest_lot`. One row for each car in the table, in ascending plain text order of `plate`. If the table is empty, the result is empty.
