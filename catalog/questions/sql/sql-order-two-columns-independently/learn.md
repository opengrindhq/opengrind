## Pattern

Pairing two lists that are each sorted on their own, by giving every row a number in each list.

## Key insight

One sort moves whole rows, so it can't put two columns in two different orders. Make one list for each column and give every row its own number in it, even when values are equal. Both lists then have the same numbers, each exactly once, so a join on the number pairs them without losing or doubling a row.

## Questions that lead there

1. Which plot has the least rain, and which has the most sun? What goes in slot 1? (picture: plots)
2. Sort the table by rain, then by sun downward. Read the sun column from the top. Is it going down? (picture: one-sort)
3. When does the second sort key do anything at all? (picture: one-sort)
4. Now each column has a list of its own. What does each row need before we can line the two lists up? (picture: numbering)
5. Two plots share the most rain. If equal values share a place, which place does nobody get? (picture: numbering)
6. Join the lists on those places. Which rain value finds no partner, and which rows come twice? (picture: shared-places)
7. Now every row has its own number. How many partners does each row find, and why can none be missing? (picture: pairing)
8. Someone removes repeated values first, to avoid ties. How many rows come back for four plots? (picture: repeats)

## Traps

- **One sort for both columns.** The candidate orders the table by rain and then by sun downward. The example passes. Ask: "Does your sun column go down all the way?" Let them run `driest-not-sunniest`.
- **Equal values sharing a place.** The candidate numbers with a rank, so some rows are doubled and others lost. Ask: "Three plots have a rain value of 4. Which slot does each one get?" Let them run `dup-in-both`.
- **Dropping repeats.** The candidate takes the distinct values first and numbers those. Ask: "If all four plots have rain 5, how many values should the rain list hold?" Let them run `identical-rain`.
- **Joining on the value.** The candidate matches rain to sun where the values are equal, not the slots. Ask: "Rain 9 and sun 9 are equal. Is that why they would share a slot?" Let them run `same-pair`.
- **Keeping each plot's own pair.** The candidate lists the plots as they are. Ask: "Is the first row of your answer the smallest rain in the table?" Let them run `twelve-plots`.

## Prerequisites

- Sorting by more than one column, upward and downward.
- Joining two queries on a shared column, and why a repeated key gives extra rows.
- What `DISTINCT` removes.
- What a window function is, at least in outline.
