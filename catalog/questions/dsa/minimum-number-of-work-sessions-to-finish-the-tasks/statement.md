You have a list `tasks` of work items. Item `i` takes `tasks[i]` hours.

A work session can hold several items as long as their hours add up to at most `session_time`. Each item must be finished inside one session, so an item cannot be split between two sessions. Items can be done in any order.

Return the fewest sessions that can hold all the items.

## Constraints

- `1 <= tasks.length <= 14`
- `1 <= tasks[i] <= 10`
- `max(tasks) <= session_time <= 15`
