You have a list of events. Event `i` is a pair `[start, end]`: it runs on every day from `start` to `end`, both included.

To attend an event, you go on any one day in its range. You can attend at most one event a day.

Return the largest number of events you can attend.

The events come in no particular order, and two events can be identical. The picture shows the fourth example: a row for each event, with the days it runs on tinted.

<figure data-figure="question"></figure>

## Constraints

- `1 <= events.length <= 10^5`
- `events[i].length == 2`
- `1 <= start <= end <= 10^5`
