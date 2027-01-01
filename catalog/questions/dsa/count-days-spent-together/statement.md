Alice and Bob each visit the same city once in the same year. You get four dates as strings in `MM-DD` form: `arrive_alice` and `leave_alice` for Alice's stay, and `arrive_bob` and `leave_bob` for Bob's.

A person is in the city on the arrival day, on the departure day and on every day between them.

<figure data-figure="question"></figure>

Return the number of days on which both are in the city. If there is no such day, return 0.

The year is not a leap year, so February has 28 days.

## Constraints

- Each date is a real day of that year, written with exactly 5 characters.
- Each arrival is on or before the same person's departure.
