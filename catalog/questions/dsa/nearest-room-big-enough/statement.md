A hotel has rooms. Each room has an id and a size, and no two rooms share an id. The list `rooms` holds one `[id, size]` pair per room.

You are also given `queries`. Each query is `[preferred, minSize]`, and it asks for one room that meets both of these rules:

- The room's size is at least `minSize`.
- The room's id is as close as possible to `preferred`, where closeness is the absolute difference between the two ids.

If two rooms that meet the size rule are equally close, answer with the one that has the smaller id. When no room is big enough, the answer is -1.

Return one answer per query, in the same order as the queries.

## Constraints

- `1 <= rooms.length <= 10^5`
- `1 <= queries.length <= 10^4`
- `1 <= id <= 10^7` for every room, and every room id is different.
- `1 <= size <= 10^7` for every room.
- `1 <= preferred <= 10^7` and `1 <= minSize <= 10^7` for every query.
