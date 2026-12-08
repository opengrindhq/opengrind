A bike-share depot splits its staff into crews. Each row of `crew_members` is one member of a crew. `member_id` is unique. `member_name` may repeat, because two members can share a name. `crew_code` is the crew the member belongs to, and it is never NULL.

For every member, return their `member_id`, their `member_name`, and `crew_size`: the number of members in their crew, counting the member themself. A crew with one member has a `crew_size` of 1. Every member appears in the result exactly once. All members of one crew show the same `crew_size`.

If the table is empty, the result is empty.

## Output

Three columns: `member_id`, `member_name`, `crew_size`. One row for each member of `crew_members`. The rows can come in any order.
