A film company puts crew members on sets. Each row of `crew_postings` is one posting: one crew member working in one unit. `member_id` identifies the crew member, `unit` names the unit, and `home_flag` is 'Y' when that unit is the member's home unit and 'N' otherwise. None of the three columns is ever NULL. Every member has at least one posting, and no member has two postings in the same unit.

A member with exactly one posting has that unit as home, whatever its flag says. A member with two or more postings has exactly one posting flagged 'Y', and that unit is their home.

Return the home unit of every crew member, so that each member appears exactly once. If the table is empty, return no rows.

## Output

Two columns, `member_id` and `unit`, with one row for each crew member. The rows can come in any order.
