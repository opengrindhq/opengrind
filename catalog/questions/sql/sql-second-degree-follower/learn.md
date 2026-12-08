## Pattern

Matching one entity against rows that point at it from two directions, then counting the distinct partners on one side.

## Key insight

Both tests must be about the same gardener. Count the different other gardeners who watch them, and keep the gardener only when they also watch someone else. Self rows are not real watches, and a repeated pair counts once.

## Questions that lead there

1. In the example, who watches Bo, and whom does Bo watch? List each side on its own.
2. Ed is watched by Bo and watches nobody. Should Ed be returned? Which test does Ed fail?
3. Jo watches Ivy on three rows in the duplicate test. How many rows point at Ivy, and how many different gardeners are they?
4. A gardener whose only watch is themself: does that row show they watch someone else?
5. How could you collect, for one gardener, the rows that point at them and the rows they start, so both tests use that same gardener?
6. Once each gardener has both sides, which rows must go before you count, and what exactly should you count?
7. After counting, which column decides the order of the handles, and what should the order be?

## Traps

- **Counting rows, not watchers.** They count every watch row that points at a gardener, so a repeated pair is counted again. Ask: "If Jo watches Ivy on three rows, how many different gardeners watch Ivy?" Run `duplicate-watch`.
- **Keeping gardeners who are only watched.** They accept anyone with followers, even when that gardener watches nobody. Ask: "Lou has two watchers and watches nobody. Should Lou pass the second test?" Run `followers-only`.
- **Keeping gardeners who only watch.** They accept anyone who starts a watch, even when nobody watches them. Ask: "Pim watches Quin, and nobody watches Pim. Does Pim pass the first test?" Run `follows-only`.
- **Letting self rows count.** They treat a gardener watching themself as a real watch. Ask: "Tam watches only Tam. Is that a watch of someone else?" Run `self-follow`.

## Prerequisites

- Joining one table to another under two different names.
- Counting distinct values inside each group.
- Filtering out rows where two ids are the same.
- Sorting text with ORDER BY.
