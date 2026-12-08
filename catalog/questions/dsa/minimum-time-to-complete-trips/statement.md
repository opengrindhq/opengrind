Several buses each make trips one after another. Bus `i` takes `time[i]` to finish one trip, and its next trip starts the moment the last one ends. All buses start at time 0 and work independently of each other. A trip counts only once it has finished.

Given the trip times and a target number of trips, return the least time in which the buses together finish at least that many trips.

## Constraints

- `1 <= time.length <= 10^5`
- `1 <= time[i], totalTrips <= 10^7`
