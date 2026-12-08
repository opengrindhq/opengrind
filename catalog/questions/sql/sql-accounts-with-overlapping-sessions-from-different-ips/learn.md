## Pattern

Pairing the rows of one owner to find two time spans that touch, with a condition on a second column.

## Key insight

Two spans share a moment when each one starts no later than the other one ends. Equal times count, so a session ending at 19:00:00 overlaps one starting at 19:00:00. The different-address test applies to the pair, not to one session.

## Questions that lead there

1. In the example, which viewer should be flagged? Name the two sessions that show it.
2. Viewer 2 has two sessions on the same address. Do they overlap, and does that flag viewer 2?
3. Take viewer 3's two sessions. Is there any gap between them, and does a gap share a moment?
4. Viewer 7 has one session ending at 19:00:00 and another starting at 19:00:00. Is there a second they both cover?
5. Given two sessions on different addresses, what can you compare among their four times to tell whether they share a moment?
6. How would you line up each session with every other session of the same viewer, so that each pair is checked?
7. Once you have the clashing pairs, what do you still need to do so a viewer with several clashing pairs appears once?

## Traps

- **Strict boundary.** They use a less-than test, so two sessions that meet at one second are missed. Ask: "Viewer 7 logs out at 19:00:00 and another login starts at 19:00:00. Is there one moment both sessions cover?" Run `touching-boundary`.
- **Same-address flag.** They flag any two overlapping sessions, even when both came from one address. Ask: "If both sessions came from one address, how many devices were in use?" Run `same-device-overlap`.
- **Repeated rows.** They return one row for each clashing pair. Ask: "How many clashing pairs does viewer 11 have, and how many rows should show for viewer 11?" Run `repeated-viewer`.
- **One-way check.** They assume the session that starts first also ends first, so a session inside another gets missed. Ask: "In viewer 15's two sessions, which one lies inside the other, and does the check still see them clash?" Run `contained-session`.

## Prerequisites

- Joining a table to itself under two aliases.
- Comparing text times written in the same fixed format.
- Combining several conditions with AND.
- Removing repeated rows from a result.
