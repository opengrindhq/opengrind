A transit network records where and when riders tap in and tap out. Report the average time between two stations. Implement the class `UndergroundSystem`:

- `check_in(id, station_name, t)`: rider `id` taps in at `station_name` at time `t`.
- `check_out(id, station_name, t)`: rider `id` taps out at `station_name` at time `t`. This ends the trip that began at their latest tap-in. The trip took the time between the two taps.
- `get_average_time(start_station, end_station)`: return the average time of all finished trips from `start_station` to `end_station`.

Direction matters: a trip from B to A doesn't count for A to B. A trip may also start and end at the same station.

<figure data-figure="question"></figure>

A rider is inside at most once at a time, and may ride again after tapping out. Every tap-out has a tap-in before it, with a smaller `t`. Calls of different riders may come with their times out of order.

At least one trip from `start_station` to `end_station` has finished before each call to `get_average_time`. An answer within 10^-5 of the true value is accepted.

## Constraints

- `1 <= id, t <= 10^6`
- Station names have 1 to 10 characters, each a letter or a digit.
- At most 2 * 10^4 calls in total to `check_in`, `check_out` and `get_average_time`.
