## Pattern

Finding the middle row or rows of each group, once every group is in a fixed order. An odd group gives one row and an even group gives two.

## Key insight

The middle is a place in line, not a pay. Give each technician a place of their own in the shop's line, with equal pays settled by tech_id. Then the shop's size alone says which places to keep: (count + 1) / 2 and (count + 2) / 2, in whole-number division. For an odd count the two are the same place.

## Questions that lead there

1. Look at the table (picture: staff). Alder has three technicians and Birch has four. How many should each shop give back?
2. What would put each shop's technicians in a line of their own, lowest pay first, without losing a row? (picture: lines)
3. In Alder, techs 24 and 39 earn the same. If we sort by pay alone, who takes the second place? What makes that certain? (picture: lines)
4. In a line of four, how many people stand before and after the second place? Which other place is just as near the middle? (picture: middle)
5. Try half the count, and the place after it. Does that work for four? For three? (picture: middle)
6. What if you add one, or two, before you halve? Work it out for one, three and four. (picture: middle)
7. Each row knows its place. How can it also know its shop's size, without folding the shop into one row? (picture: cut)
8. Why can't the filter sit in the same SELECT that works out the places? Where does it go? (picture: cut)
9. Someone finds Alder's middle pay and returns everyone who earns it. Who comes back by mistake? What does RANK, ordered by pay alone, do to the same two technicians? (picture: shared-pay)
10. Without a window function, how could you work out one technician's place by counting? (picture: ahead)

## Traps

- **Returning everyone on the middle pay.** The candidate finds the middle pay, or uses RANK ordered by pay alone, so equal pays stay together. Ask: "A shop has three technicians, and two share the middle pay. How many rows should come back, and how many does your query give?" Let them run `tied-middle-pay`.
- **Halving the count and taking the next place too.** Right for an even count, one row too many for an odd one. Ask: "Five technicians, all paid differently. How many rows should come back?" Let them run `odd-count-shop`.
- **Keeping one middle place for every shop.** Ask: "A shop has four technicians. How many rows does your query return for it?" Let them run `even-count-shop`.
- **Leaving tech_id out of the count of who is ahead.** Equal pays then get the same place. Ask: "If all four pays match, how many technicians come before tech 20?" Let them run `all-pay-equal`.

## Prerequisites

- Sorting by more than one column, and what a tie does to the order.
- Counting rows per group, and why a group folds them into one row.
- Whole-number division, which drops the half.
- Writing a query in named steps with WITH.
- What a window function is, at least in outline.
