## Pattern

Read one table from two sides: join it to each gardener twice, once for the rows that point at the gardener and once for the rows that start there. Then count the different people on one side.

## Key insight

Both tests are about the same gardener, so each side is joined to that gardener, and a gardener with nothing on one side drops out. The two sides multiply each other's rows, so the count must be of different watchers, never of rows. Each side reads the table on its own, so each must refuse self rows on its own.

## Questions that lead there

1. Look at the rows with names (picture: garden). Which rows are not real watches, and which pair is stored more than once?
2. For each gardener, who is on the watched-by side and who is on the watches side? Who has a name on both? (picture: both-tests)
3. To find who watches a gardener, which column of the watch row must equal the gardener's id? Which matching rows must be refused? (picture: first-join)
4. Pia has a row pointing at Pia. Why does Pia have no row after the first join? (picture: first-join)
5. For the second test, which column must equal the gardener's id now? What happens to Sol? (picture: second-join)
6. Rio has several rows on each side. How many rows does Rio have after both joins, and why? (picture: second-join)
7. What does a count of rows give for Rio, and what should the count be? What exactly must we count? (picture: count)
8. Suppose only one of the two joins refuses self rows. Who comes back wrongly in each case? (picture: self-sides)
9. The rows are right. What is still not promised about them? (picture: sorted)
10. The second test needs only a yes or a no. How could we ask it without adding rows, and why must we still count different watchers? (picture: yes-or-no)

## Traps

- **Counting a repeated pair twice.** They count every row that points at a gardener. Ask: "Jo watches Ivy on three rows. How many gardeners is that?" Run `duplicate-watch`.
- **Counting the joined rows.** They join both sides, then count rows. Ask: "Rio has several rows on each side. How many rows does the join make for Rio?" Run `self-rows-and-repeats`.
- **Accepting one side.** They keep a gardener who passes either test. Ask: "Lou has two watchers and watches nobody. Which test does Lou fail?" Run `followers-only`.
- **Letting self rows count.** They treat a gardener watching themself as a real watch. Ask: "Tam watches only Tam. Is that a watch of someone else?" Run `self-follow`.
- **Refusing self rows on one side only.** They write the condition for whom a gardener watches, and forget it for who watches the gardener. Ask: "The only row pointing at Pia is Pia's own. Who else watches Pia?" Run `self-rows-and-repeats`.

## Prerequisites

- Joining two tables on a shared id.
- Reading the same table twice under two short names.
- Putting a second condition in a join.
- Grouping rows, and counting the different values in a group.
