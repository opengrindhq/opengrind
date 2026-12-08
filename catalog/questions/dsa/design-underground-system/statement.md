A transit network records when riders tap in at one station and when they tap out at another. Each completed trip is timed from its tap-in to its tap-out.

Implement the class `UndergroundSystem`, with these methods:

- `check_in(id, station_name, t)`: rider `id` taps in at `station_name` at time `t`. A rider can only be tapped in at one place at a time, but after tapping out may tap in again later.
- `check_out(id, station_name, t)`: rider `id` taps out at `station_name` at time `t`. This completes the trip that began with the matching tap-in.
- `get_average_time(start_station, end_station)`: return the average duration of all completed trips that went from `start_station` to `end_station`. Direction matters: a trip from B to A does not count toward A to B. At least one such trip has finished before this method is called.

Taps arrive in time order, and every tap-out follows its rider's tap-in, so every duration is positive. An answer within 10^-5 of the true value is accepted.

## Constraints

- `1 <= id, t <= 10^6`
- Station names have 1 to 10 characters, each a letter or a digit.
- At most 2 * 10^4 calls in total to `check_in`, `check_out` and `get_average_time`.
