## Pattern

A single pass that carries two numbers: a total that only grows, and a run that is reset.

## Key insight

Today's numbers follow from yesterday's and one new letter. The absences so far never go back down. The late days in a row grow by one on a late day, and any other day sets them back to zero.

## Questions that lead there

1. Show `question`. Does one late day break a rule on its own? What about three late days spread apart?
2. How would you check the record with no cleverness at all, one day at a time? Show `recount`, then step through it.
3. Look down the first column of the grid. How many times was day 0 read? What did the day before already know?
4. Which two numbers would you want from the day before?
5. What does a late day do to each number? What does a present day do? And an absence? Show `carry`, then step through it.
6. When can you stop before the end of the record? Show `third-late`.
7. A present day comes between two absences. Does it help? Show `second-absence`.

## Traps

- **Counting every late day.** Ask: "Are late days spread apart a problem under the rule?" Let them run `lates-in-pairs`.
- **Allowing two absences.** Ask: "Is two absences fewer than two?" Let them run `two-absences`.
- **Letting a late run carry across an absence.** Ask: "Does an absence break a run of late days?" Let them run `absence-between-lates`.
- **Checking the late run only after the loop.** Ask: "What is the late run after a later present day?" Let them run `late-run-in-middle`.

## Prerequisites

- Looping over a string once.
- Keeping a counter, and setting it back to zero at the right moment.
