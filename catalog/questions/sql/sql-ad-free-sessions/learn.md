## Pattern

Keeping the rows of one table that have no matching row in another, where a match needs the same viewer and a time inside a range. The running example has four sessions and four ads on one evening. Session 1 has two ads inside it, session 2 has none, session 3 has one at its exact end, and the viewer of session 4 has no ads at all.

## Key insight

"No ad" is about all of a viewer's ads together, so no single joined row can prove it. Go through the sessions one at a time and search for an ad of the same viewer inside the session, ends included. Keep the session when nothing is found. A viewer with no ads then needs no special rule.

## Questions that lead there

1. Look at the sessions and the ads on the clock. Which sessions had no ad for their own viewer? (picture: evening)
2. Take session 3. Viewer 10's ad at 20:25 falls inside its times. Does it count, and why not? (picture: one-session)
3. Viewer 11's ad comes at 20:50, exactly when session 3 ends. Does that one count? (picture: one-session)
4. Join each session to its viewer's ads and keep the rows whose ad is outside. Why does session 1 come back, and where did session 4 go? (picture: row-by-row)
5. Can one joined row tell you that a session had no ad? What would you have to look at instead? (picture: row-by-row)
6. For each session, search the ads with your two tests. Which sessions find nothing, and does session 4 need a rule of its own? (picture: nothing-found)
7. Take the viewer test out of the search, then put it back and use `>` and `<` for the time. Which session goes wrong each time? (picture: missing-test)
8. If you keep every session in a join and attach only the ads that count, what does session 2's row look like? Where must the time test go? (picture: empty-ads)

## Traps

- **Strict ends.** The query compares times with `>` and `<`, so an ad at the exact start or end is missed. Ask: "An ad is shown at 10:00:00 and the session starts at 10:00:00. Is the ad inside?" Let them run `boundary-ad`.
- **Another viewer's ad.** The query tests only the time. Ask: "Two people watch at the same time, and one of them sees an ad. Whose session does it count against?" Let them run `other-viewer-ad`.
- **Losing viewers with no ads.** A plain join gives their sessions no row, so no later test can keep them. Ask: "What does the join give for a session whose viewer has no ads?" Let them run `no-ad-events`.
- **The time test in the wrong clause.** The query keeps every session in the join, then tests the time in `WHERE`, so one ad outside is enough to keep a session. Ask: "Session 1 has two ads inside and one after it ends. Which of its three rows passes your test?" Let them run `four-sessions-one-evening`.

## Prerequisites

- Matching rows of two tables on a shared id, and what a join does with a row that has no match.
- Filtering rows with `WHERE`, and `BETWEEN`, which includes both ends.
- Times written as `YYYY-MM-DD HH:MM:SS` text, which sort in time order.
- A subquery: a query inside another query.
