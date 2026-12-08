## Pattern

A total per group, where every member of the group must stay in the answer even with no rows, and then a filter on that total.

## Key insight

Round each shift on its own before adding, total the shifts for each baker, and count a baker with no shifts as 0. Keep every baker, then keep only totals strictly below the required hours times 60.

## Questions that lead there

1. For one baker in the example, how many minutes did they work? Work it out shift by shift.
2. Take a baker with two shifts, one of 30 seconds and one of 61 seconds. If you add the seconds first and round once, do you get the same answer as rounding each shift?
3. Sam has no shift rows at all. Does Sam show up when you read the shifts table? Should Sam be in the answer?
4. If you start from the shifts table and then look up the bakers, which bakers can you miss?
5. A baker has 2 required hours. How many minutes is that, and should a baker who worked exactly that many minutes be returned?
6. Where does the rounding happen, and where does the adding per baker happen?
7. Once every baker has a total, which ones are returned, and what exact comparison decides it?

## Traps

- **Dropping bakers with no shifts.** They start from the shifts and never see a baker with none. Ask: Ivy has no shift rows, so what would your result show for Ivy? Run `nobody-clocked-in`.
- **Rounding the total once.** They add the raw seconds and round at the end. Ask: what does a 30 second shift count as on its own, and does adding it to another one still give the same total? Run `partial-minute`.
- **Keeping the exact match.** They return a baker who worked exactly the required time. Ask: Ada worked exactly the required hours, so should she be on the list? Run `exact-required`.
- **Grouping by name.** They total by name, so two bakers with the same name merge. Ask: what tells two bakers apart in the shifts table? Run `same-name-bakers`.

## Prerequisites

- Joining one table to another so every row of the first table is kept.
- Summing a column within groups.
- Turning timestamp text into seconds with strftime and doing arithmetic on it.
- Filtering rows on a computed total with a comparison.
