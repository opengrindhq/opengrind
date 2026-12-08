## Pattern

Finding the middle item of each group once the group is put in order. The answer is one row for an odd group and two rows for an even one.

## Key insight

Once every technician has a fixed place in the line for their shop, the middle is just two place numbers: (count + 1) / 2 and (count + 2) / 2, using whole-number division. Equal pays still need a fixed order, so the lower tech_id goes first.

## Questions that lead there

1. In Riverside, who is paid the least and who the most? Which two technicians sit in the middle?
2. Riverside has four technicians and Lakeside has two. How many of each are in the middle, and why?
3. If two technicians were paid exactly the same, who would be first in line? What would you need to decide that?
4. Give every technician a number in the line for their own shop. What number does the lowest-paid one get?
5. Take a shop with five technicians. Which numbers are the middle? Now take one with four. Is there one rule that gives both?
6. Write that rule with whole-number division. What happens to a shop with one technician?

## Traps

- **Returning everyone on the middle pay.** Ask: "A shop has three technicians, and two share the middle pay. How many rows should come back, and how many does your query give?" Let them run `tied-middle-pay`.
- **Keeping one middle place for every shop.** Ask: "A shop has four technicians. How many rows does your query return for it?" Let them run `even-count-shop`.
- **Using count divided by two and that plus one.** Ask: "Five technicians, all paid differently. How many rows should come back?" Let them run `odd-count-shop`.
- **Leaving the id out of the order.** Equal pays then get the same place, so the count of colleagues ahead of each one is the same. Ask: "If all four pays match, how many technicians come before tech 20?" Let them run `all-pay-equal`.

## Prerequisites

- Putting rows in order inside groups, and what a tie does to that order.
- Counting rows per group, and how whole-number division rounds.
- Writing a query in named steps (WITH) before the final select.
