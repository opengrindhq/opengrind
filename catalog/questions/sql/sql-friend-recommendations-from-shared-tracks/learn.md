## Pattern

Finding pairs of people with enough in common: join a table to itself on what must match, keep one row for each pair and shared thing, count for each pair, then leave out the pairs that are already linked.

## Key insight

The table holds plays, but the rule counts tracks. The day decides whether two plays match, and then it has no part in the count. So match on track and day, keep one row for each pair and track, and only then count. A friendship is stored in one order, so look for it in both.

## Questions that lead there

1. What does one row of each table say, and which two members are friends? (picture: plays)
2. Reading by hand, which tracks do members 1 and 2 share, and on which days? (picture: by-hand)
3. Members 1 and 3 both played track 11. Why is it not shared? (picture: by-hand)
4. Both plays of a match are in the same table. How would you put them side by side, and what must be equal? (picture: match)
5. Members 1 and 3 have three rows after the join. How many tracks is that, and where does the extra row come from? (picture: match)
6. Both copies hold everyone's plays. What does one of member 1's own plays match in the second copy? (picture: itself)
7. What should be left of those rows before you count, and what does one group hold? (picture: count)
8. What happens to members 1 and 2 if the day is part of the group? (picture: per-day)
9. The friendship is stored as 3 and 2. How do you find it for the pair 2 and 3? (picture: friends)
10. Read the final rows aloud. Why does the one pair give two rows? (picture: friends)

## Traps

- **Counting plays.** The matching rows are counted, so one track played many times looks like many tracks. Ask: "Member 5 plays track 20 three times and member 6 plays it once. How many tracks do they share?" Let them run `repeat-plays-one-track`.
- **Forgetting the day.** Plays are matched on the track alone, so a track played on different days counts as shared. Ask: "What must be equal in two plays before they match?" Let them run `three-members`.
- **Asking for one day.** The day stays in the group, so all three tracks must fall on one day. Ask: "Members 11 and 12 share one track on each of three days. What does your query return for them?" Let them run `spread-across-days`.
- **Checking one order.** The friendship is looked for only in the order of the pair. Ask: "If the row lists the larger id first, do both of your rows find it?" Let them run `reverse-friend-stored`.
- **Pairing a member with themselves.** The join never says that the two members must be different, so each play matches itself. Ask: "Member 31 played three tracks. Does your query recommend member 31 to member 31?" Let them run `self-and-duplicate`.

## Prerequisites

- Joining a table to itself under two names.
- Removing repeated rows from a result.
- Grouping rows, and testing a group's count.
- Checking that no matching row exists in another table.
