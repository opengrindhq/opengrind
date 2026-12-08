A ferry line keeps one row for each crew member in `ferry_crew`. Each `crew_id` is unique, and two crew members can have the same `full_name`. `pay` is the monthly pay in pounds and is never NULL. `lead_id` holds the `crew_id` of the person who leads that crew member. It is NULL when the crew member has no lead, which is the case for the top of the chain. A `lead_id` does not have to match a row of the table.

Return the `full_name` of every crew member whose `pay` is higher than the `pay` of their lead. A crew member with no lead is not returned. A crew member whose `lead_id` matches no row of the table is not returned either. Equal pay is not higher, so an equal pair is not returned. Each qualifying crew member gives one row, even when the name is shared with another crew member.

## Output

One column, `full_name`, with one row for each crew member who meets the condition. The rows can come in any order.
