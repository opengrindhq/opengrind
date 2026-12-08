## Pattern

Keeping the rows that have no matching partner in a second table, matched on a shared key and a time range.

## Key insight

A session is kept only when its own viewer has no ad inside the session window, with both ends counted. A viewer with no ad rows has nothing to match, so all of their sessions stay.

## Questions that lead there

1. In the example, which ads belong to viewer 10, and what times are they shown?
2. Session 1 runs from 20:00:00 to 20:40:00. Is the ad at 20:15:00 inside that window? What does that do to session 1?
3. The ad at 21:05:00 belongs to viewer 12. Could it ever remove a session of viewer 10? Why not?
4. Session 3 belongs to viewer 11, whose only ad is at 20:45:00. Does that ad fall inside session 3's window?
5. If you join session 1 to its viewer's ads inside its window, how many rows come back? How many rows should session 1 keep in the answer?
6. A viewer has sessions and no ad rows at all. What does a plain join return for those sessions?
7. For each session, can you ask directly whether a matching ad exists, and keep only the sessions where the answer is no?

## Traps

- **Strict edges.** They compare times with less-than and greater-than, so an ad at the exact start or end is missed. Ask: An ad is shown at 10:00:00 and the session starts at 10:00:00. Is the ad inside? Run `boundary-ad`.
- **Other viewers' ads.** They let any viewer's ad remove a session. Ask: Two viewers watch at the same time, and only one of them sees an ad. Whose session should lose? Run `other-viewer-ad`.
- **Silent viewers vanish.** They use an inner join, and a viewer with no ad rows drops out along with all their sessions. Ask: What does a join return for a session whose viewer has no ad rows? Run `no-ad-events`.
- **One outside ad is enough.** They keep a session because one of its viewer's ads falls outside the window, and ignore the ads inside it. Ask: Session 1 has ads inside its window and one just before it. Should it stay? Run `repeated-ads`.

## Prerequisites

- Joining two tables on a shared column.
- Comparing text timestamps with BETWEEN and AND.
- Writing a subquery that refers to the row of the outer query.
- Telling apart a row that has no partner from a row that has one.
