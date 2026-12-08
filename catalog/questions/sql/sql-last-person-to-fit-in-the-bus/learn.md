## Pattern

Keeping rows while a total stays within a limit, where the total builds up in a fixed order.

## Key insight

Each rider's combined weight depends on everyone who boarded before them, so the figure must be built in boarding order, one row at a time. Once every row has its figure, the answer is the last row that stays within the limit.

## Questions that lead there

1. In the example, add up the weights in queue order by hand. Which rider takes the total over 1000 kg?
2. Could Rhea board on her own weight? Does her own weight decide it?
3. What should Pell's figure include, and what does it come to?
4. If you looked only at each rider's own weight, which rider would you pick? Is that right here?
5. How would you get, for every row at once, the combined weight of everyone up to that queue number?
6. Once each row has its figure, which rows are still within the limit, and which of them comes last in the queue?
7. What should the answer be if the first rider already weighs more than the limit?

## Traps

- **Judging each rider by their own weight.** Ask: does Rhea's own weight tell you whether the bus can take her? Let them run `running-total-skip`.
- **Treating the limit as exclusive.** Ask: what does a total of exactly 1000 kg mean for the bus? Let them run `exact-limit-hit`.
- **Assuming the first rider always boards.** Ask: what does your query return when the first rider is already over the limit? Let them run `first-too-heavy`.
- **Forgetting the everyone-fits case.** Ask: if the total never passes the limit, which rider is the last one? Let them run `everyone-fits`.

## Prerequisites

- Filtering rows with WHERE and a comparison.
- Ordering rows by a number, and taking the first row of that order.
- A total that grows row by row in a fixed order.
- Reading a table where every value is filled in.
