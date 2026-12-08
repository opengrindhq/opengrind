## Fill each booking flight by flight

For every booking, add its seats to each flight from `first` to `last`. When all bookings are in, each flight's total is ready.

This is correct and easy to write. But a booking can cover the whole row, and there can be 20,000 bookings over 20,000 flights. That's up to 400 million additions: O(n × m) time, O(n) space.

## Record where each booking starts and stops

A booking changes the seats only at two points: it adds seats at flight `first`, and the seats stop at flight `last + 1`. So record just those two changes. Use a list one longer than `n`, so a booking ending at flight `n` has a place to take its seats back.

Then walk through the flights from left to right, carrying a total along. At each flight, add that flight's recorded change to the total. The total is the seats reserved on that flight.

Take the first example, `n = 3` with bookings `[1, 2, 10]` and `[2, 3, 5]`. The changes are: `+10` at flight 1, `-10` at flight 3, `+5` at flight 2, and `-5` at flight 4. Walking through: flight 1 has `+10`, total 10. Flight 2 has `+5`, total 15. Flight 3 has `-10`, total 5. The answer is `[10, 15, 5]`.

O(n + m) time: one pass over the bookings and one pass over the flights. O(n) space for the list of changes.
