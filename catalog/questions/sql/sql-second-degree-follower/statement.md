A community garden keeps a list of its gardeners. Each row of `gardeners` is one gardener. `gardener_id` is unique. `handle` is the gardener's name: it is unique, all lowercase and never NULL.

Each row of `watches` says that the gardener `watcher_id` watches the gardener `watched_id`. Both are ids from `gardeners`, and neither is ever NULL. The same pair can be on more than one row.

A row where `watcher_id` and `watched_id` are the same gardener is not a real watch. Ignore it.

Return every gardener who passes both tests:

- at least one other gardener watches them;
- they watch at least one other gardener.

For each one, also give `watcher_count`, the number of different other gardeners who watch them. A repeated pair counts once.

## Output

Two columns, `handle` and `watcher_count`, with one row for each gardener returned, sorted by `handle` from A to Z. If no gardener passes both tests, return no rows.
