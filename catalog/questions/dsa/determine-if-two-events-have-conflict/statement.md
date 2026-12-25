Two events happen on the same day. Each one is given as a list of two times, its start and its end. Both of those times count as part of the event. Times are written as `HH:MM` in 24-hour form.

Two events clash when they share at least one moment. A single shared moment is enough.

<figure data-figure="question"></figure>

Given `event1` and `event2`, return `true` if they clash, and `false` otherwise.

## Constraints

- Each event is a list of exactly two times.
- Every time has the form `HH:MM`, from `00:00` to `23:59`.
- In each event, the start is not later than the end. They can be equal, and then the event is a single moment.
