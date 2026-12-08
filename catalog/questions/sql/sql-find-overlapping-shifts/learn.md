## Pattern

Finding the rows in a group that share some stretch of time with another row in the same group.

## Key insight

Two shifts share time when each one starts before the other one ends. A shift that ends exactly when another starts only touches it. Check each shift against the other shifts of its own baker, and count each shift once, however many clashes it has.

## Questions that lead there

1. In the example, which of Ana's two shifts share some time? Write down the stretch they share.
2. Ben has one shift inside another. Does the short shift clash with the long one? Does the long one clash with the short one?
3. Cal's shifts clash in time with Ana's and Ben's. Should those clashes count for Cal? Why or why not?
4. If one shift ends at 12:00 and another starts at 12:00, is there any time they both cover?
5. For one shift, what do you have to compare it with to decide whether it clashes with anything?
6. If a shift clashes with two others, how many times should it be counted?
7. Which bakers should be in the result, and what number belongs next to a baker with no clashes?

## Traps

- **Counting touching shifts.** They allow a shift to start the moment another ends. Ask: Do the 10:00 shifts of Dee share any time? Let them run `endpoint-touch`.
- **Missing the short shift.** They count a shift only when another starts inside it. Ask: Does Hal's 09:00 to 10:00 shift share time with his long shift? Does any other shift start inside it? Let them run `nested-shift`.
- **Dropping bakers with no clash.** They use a join that loses bakers with no partner. Ask: Is Rhea in your result, and what number do you show for her? Let them run `no-overlap-baker`.
- **Comparing clock times alone.** They match shifts by time of day and forget the date. Ask: Do two shifts at 08:00 on different days share any time? Let them run `other-day-same-time`.

## Prerequisites

- Comparing timestamps stored as text in one fixed format.
- Matching a table against itself, one row against the others.
- Grouping rows and counting per group.
- Reading time intervals laid out on a line.
