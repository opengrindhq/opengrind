## Check every record

Each of the `n` days is `A`, `L` or `P`, so there are 3 to the power `n` records. Build each one, count its `A`s, and look for `LLL`. For three days there are 27 records, and this approach gets every one right. It is still hopeless for long records: the work is O(3^n · n) time, and it only needs O(n) space for one record at a time.

## Count by absences and trailing late days

What the next day needs from the past is small. It only cares how many absences there have been, which is 0 or 1 because a second one already spoils the record, and how many late days end the record, which is 0, 1 or 2. That gives six pairs. Keep a count of records for each pair.

Each day moves every count forward:

- A present day lands in the pairs with no late run, keeping the absence count.
- An absent day moves records with no absence so far into the pair with one absence.
- A late day adds one to the late run, unless the run is already two.

Walk through `n = 3`. The counts after each day, for the pairs (absences, late run) in the order 0,0 / 0,1 / 0,2 / 1,0 / 1,1 / 1,2:

| Day | 0,0 | 0,1 | 0,2 | 1,0 | 1,1 | 1,2 | Total |
|---|---|---|---|---|---|---|---|
| 1 | 1 | 1 | 0 | 1 | 0 | 0 | 3 |
| 2 | 2 | 1 | 1 | 3 | 1 | 0 | 8 |
| 3 | 4 | 2 | 1 | 8 | 3 | 1 | 19 |

The last row adds up to 19, the first example's answer.

Each day does the same fixed amount of work, so the time is O(n) and the space is O(1).
