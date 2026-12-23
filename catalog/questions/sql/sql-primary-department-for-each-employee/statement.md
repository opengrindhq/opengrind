A film company puts its crew members in units. Each row of `crew_postings` is one posting: the crew member `member_id` works in `unit`. A member can have several postings, each in a different unit. `home_flag` is 'Y' or 'N', and no column is ever NULL.

Return each crew member's home unit:

- If the member has exactly one posting, that unit is home, whatever its flag says.
- If the member has two or more postings, exactly one of them is flagged 'Y', and that unit is home.

## Output

Two columns, `member_id` and `unit`, with one row for each crew member. The rows can come in any order. If the table is empty, return no rows.
