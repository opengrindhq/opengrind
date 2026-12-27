A hotel has rooms. Each room has an id and a size, and no two rooms share an id. The list `rooms` holds one `[id, size]` pair per room, in no particular order.

You are also given `queries`. Each query is a pair `[preferred, minSize]`, and it asks for one room:

- The room's size is at least `minSize`.
- Of the rooms that are big enough, its id is the closest to `preferred`. The distance is the absolute difference between the two ids.
- If two of them are equally close, it is the one with the smaller id.

If no room is big enough, the answer is -1.

Each query is answered on its own. No room is used up, so two queries may get the same one.

The picture below shows the rooms and queries of the fourth example.

<figure data-figure="question"></figure>

Return one answer per query, in the same order as the queries.

## Constraints

- `1 <= rooms.length <= 10^5`
- `1 <= queries.length <= 10^4`
- `1 <= id <= 10^7` for every room, and every room id is different.
- `1 <= size <= 10^7` for every room.
- `1 <= preferred <= 10^7` and `1 <= minSize <= 10^7` for every query.
