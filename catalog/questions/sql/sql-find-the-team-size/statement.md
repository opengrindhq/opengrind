A bike-share depot splits its staff into crews. Each row of `crew_members` is one member, and `crew_code` is the crew that member belongs to. `member_id` is unique, but two members can share a name. No column is ever NULL.

For every member, return the size of their crew: the number of members with the same `crew_code`, counting the member too. A member who is alone in a crew gets 1.

## Output

Three columns, `member_id`, `member_name` and `crew_size`, with one row for each member. The rows can come in any order. If the table is empty, return no rows.
