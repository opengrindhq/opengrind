## Pattern

Choosing one row per group when a flag decides which row wins, with a special case for groups that have only one row.

## Key insight

A crew member with one posting always uses that unit, whatever the flag says. A member with several postings uses the one flagged 'Y'. So the rule depends on how many postings a member has as well as on the flag.

## Questions that lead there

1. In the example, which postings does member 4 have, and which unit is their home?
2. Member 2 has one posting, flagged 'N'. Should that posting appear in the answer? Why?
3. Member 1 has two postings. What tells you which one is the home unit?
4. If you keep only the rows flagged 'Y', which members disappear from the result?
5. How could you find, for each member, how many postings they have?
6. Once you know which members have exactly one posting, how would you keep their rows alongside the flagged rows?
7. Could a single filter express both rules, the flag for members with several postings and the single posting for the rest?

## Traps

- **Dropping single unflagged postings.** They filter on the flag alone and lose members whose only posting is marked N. Ask: 'What happens to member 7 if the only rows you keep are flagged Y?' Run `single-unit-unflagged`.
- **Picking the unit by name.** They group by member and take the largest unit name, ignoring the flag. Ask: 'Does the unit name decide which unit is home, or does the flag?' Run `flag-not-last-name`.
- **Returning every posting.** They do not collapse members with several postings into one row. Ask: 'How many rows should a member with four postings give?' Run `many-postings`.
- **Using one rule for everyone.** They apply the flag rule or the single-posting rule to all members. Ask: 'In a set with both kinds of member, which rule fits member 15 and which fits member 16?' Run `mixed-flags`.

## Prerequisites

- Filtering rows with WHERE and combining conditions with OR.
- Grouping rows with GROUP BY and counting them with COUNT.
- Using a subquery that returns a list of member ids.
- Choosing a value with a CASE expression.
