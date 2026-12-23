## Pattern

Counting how many rows share each count, when two kinds of zero must survive: a row with nothing to count, and a count that no row has. Each is kept by joining from the table that must not lose rows.

## Key insight

Neither zero is in the purchase log. The visits table holds the visits with no purchases, so start from the visits. No table holds the counts that no visit has, so make a list of numbers from 0 to the largest count and start from that.

## Questions that lead there

1. There are four visits. Which purchases belong to each, and which purchase belongs to no visit? (picture: logs)
2. By hand, how many visits had 3 purchases, and how many had 2? Should 2 have a row? (picture: goal)
3. A visit needs one number: how many things that member bought that day. How would you get that from the shop's rows? (picture: tally)
4. Which visit has no tally to match? What does a plain join do with it, and what do you want instead? (picture: keep-visits)
5. Suppose you match on the day and forget the member. How many purchases does Ben's visit get, and whose are they? (picture: day-alone)
6. Every visit has its number. How do you turn that into the number of visits for each count? (picture: buckets)
7. Why is there no row for 2, and could any grouping of the visits make one? (picture: count-up)
8. How could a query write out 0, 1, 2, 3 by itself? What does it start with, and when does it stop? (picture: count-up)
9. You have the full list and the buckets. Which one goes first in the join, and what does 2 show? (picture: fill)
10. Ana's two check-ins look the same. What is lost if you keep only one? (picture: merged)
11. Nobody checked in at all. What does your list start with, and what should the answer be? (picture: nobody-came)

## Traps

- **Dropping visits with no purchases.** A plain join from visits to tallies loses them, so the row for 0 is too low. Ask: "Which visit has nothing to match, and where did it go?" Let them run `visits-without-sales`.
- **Skipping counts that no visit has.** Grouping the visits by their count gives rows only for counts some visit has. Ask: "Which row would have made a bucket for that number?" Let them run `count-gap`.
- **Merging check-ins on the same day.** Keeping one row for each member and day turns two visits into one. Ask: "If one member checks in twice on a day, how many visits is that?" Let them run `same-day-visits`.
- **Matching on the day alone.** Every visit gets the purchases of everyone who bought that day. Ask: "Whose purchases are you counting for this visit?" Let them run `stray-sales`.
- **Starting the list when there are no visits.** A list that always begins at 0 reports a row for an empty check-in log. Ask: "How many rows should come back when nobody has visited?" Let them run `no-visits`.

## Prerequisites

- Grouping rows by two columns and counting each group.
- Joining two tables on two columns, and what a join does with a row that has no match.
- NULL, and replacing it with another value.
- A query that names its steps, and one that repeats a step until nothing new turns up.
