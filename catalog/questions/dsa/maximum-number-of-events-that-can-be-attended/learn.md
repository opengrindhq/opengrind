## Pattern

Choose the most urgent event for each day. Each event needs one day from its range, and the days are scarce.

## Key insight

An event that ends sooner has fewer days to choose from. Handle it first, and give it the earliest free day in its range. That leaves the most room for the events that come later.

## Questions that lead there

1. If you could attend only one event a day, which day would you fill first?
2. Two events both cover the same day. Which one should keep it?
3. What does an event that ends early lose if you hand it a later day than it needs?
4. In what order should you handle the events so each choice is safe?
5. Once an event has taken a day, what is left for the others?
6. How do you find the earliest free day from a given start without scanning every day each time?

## Traps

- **Sorting by start day.** Ask which event should get a day it shares with a shorter event. Let them run `wide-event-trap`.
- **Using only the start day.** Ask what happens when that day is already taken. Let them run `start-day-only-trap`.
- **Forgetting the end of the range.** Ask what happens to the second event once the days run past its end. Let them run `same-day-pair`.

## Prerequisites

- Sorting pairs by one field.
- Maps or sets for days that are taken.
- Greedy choices, and why picking the earliest end first is safe (an exchange argument, at least informally).
