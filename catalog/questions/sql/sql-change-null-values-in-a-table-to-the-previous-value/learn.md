## Pattern

Fill the gaps in a column by carrying the last known value forward, in a fixed order.

## Key insight

A missing check needs the last reading before it, which can be any number of rows back. Count the readings so far, and a missing check gets the same number as that reading, because it adds nothing to the count. Rows with one number form a group with only one reading in it, so the maximum of the group is the value to copy.

## Questions that lead there

1. Look at the log (picture: log). What should check 5 show, and which check does that value come from? What about check 1?
2. Suppose each missing check copies the row just above. Which check is still empty, and why? (picture: row-above)
3. What does it say about the tank if you write 0 wherever nothing was found? (picture: row-above)
4. For each check, list the readings from the top of the log down to it. Where does the list grow, and where does it stay the same? (picture: reading-count)
5. Now count each list. Which checks have the same number as check 3, and whose reading do they need? (picture: reading-count)
6. Put the rows with the same number together. How many readings can one group hold? (picture: one-each)
7. How can you pick that one reading and write it on every row of its group? What happens in the group that has none? (picture: one-each)
8. What goes wrong at check 5 if you take the highest of all the earlier readings, without groups? (picture: highest)
9. How would you find the same reading by searching back from one missing check? Which test keeps the search from stopping too soon? (picture: look-back)

## Traps

- **Copying from the row above.** The candidate takes the value of the check just before, which can be empty too. Ask: "What does check 3 copy when check 2 is also empty?" Let them run `several-nulls-in-a-row`.
- **Filling the start with zero.** The candidate writes 0 when there is nothing to copy. Ask: "Did anyone measure an empty tank before the first reading?" Let them run `leading-nulls`.
- **Keeping the highest reading.** The candidate takes the maximum of all the earlier readings. Ask: "The level has just fallen, and the next check is missing. Which reading should it show?" Let them run `falling-levels`.
- **Treating a reading of zero as missing.** The candidate tests for 0, or for a level above 0, in place of `IS NULL`. Ask: "The gauge was read and the tank was empty. What should the next missing check show?" Let them run `empty-tank`.

## Prerequisites

- What `NULL` means, and testing for it with `IS NULL`.
- `COUNT` of a column skips `NULL`, and so does `MAX`.
- Window functions, with `PARTITION BY` and `ORDER BY` inside `OVER`.
- Naming a result with `WITH`.
