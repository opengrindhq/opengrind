## Pattern

One pass with two running counters, each reset by the right kind of day.

## Key insight

Only two facts matter: the total number of absences, and the length of the late run that is going on right now. A present or an absent day ends the late run. Once either limit is passed, the answer is no, so the rest of the record need not be read.

## Questions that lead there

1. Does one late day on its own break the rule? What about a late day with two more late days beside it?
2. What does a present day do to a run of late days?
3. Which facts about the record must you keep as you read it?
4. Can you know the answer before the last day?
5. If you counted every late day in the whole record, what would go wrong?

## Traps

- **Counting every late day.** Ask: "Are late days spread apart a problem under the rule?" Let them run `lates-in-pairs`.
- **Counting exactly two absences as allowed.** Ask: "Is two absences fewer than two?" Let them run `two-absences`.
- **Letting a late run carry across an absence.** Ask: "Does an absence break a run of late days?" Let them run `absence-between-lates`.

## Prerequisites

- Looping over a string once.
- Keeping counters and resetting them at the right moment.
