A community garden keeps a list of its gardeners. Each row of `gardeners` is one gardener. `gardener_id` is unique, and `handle` is the gardener's name. Handles are unique, never NULL, and all lowercase, so plain text order is alphabetical order.

Each row of `watches` says that the gardener `watcher_id` watches the gardener `watched_id`. Neither column is ever NULL. The same pair can appear on more than one row.

A row where `watcher_id` and `watched_id` are the same gardener is not a real watch. Ignore such rows completely.

Return every gardener who meets both of these tests:

- at least one other gardener watches them;
- they watch at least one other gardener.

For each gardener returned, give the `handle` and `watcher_count`, the number of different other gardeners who watch them. A pair repeated in `watches` counts once. If no gardener meets both tests, or the table is empty, return no rows.

## Output

Two columns, `handle` and `watcher_count`, with one row for each gardener returned, in ascending order of `handle`. Handles are unique, so there is only one possible order.
