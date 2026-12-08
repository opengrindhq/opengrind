## Pattern

Most of a large grid is empty. Count the empty part in bulk and look closely only at the few rows that are touched.

## Key insight

An empty row always seats two groups. A row with reservations seats two only if the two outer sets, seats 2 to 5 and seats 6 to 9, are both still free. Otherwise it seats one if any of the three sets is free.

## Questions that lead there

1. How many rows can the cinema have, and how many reservations can there be?
2. How many groups does a row with no reservations seat?
3. In a row with some reservations, which blocks of four seats are still free?
4. When can a row seat two groups? When can it seat only one?
5. So how many rows do you really have to look at?

## Traps

- **Dropping the middle set.** Ask: "Seats 3 and 8 are taken. Is any block of four free?" Let them run `middle-only-row`.
- **Forgetting the empty rows.** Ask how many rows have no reservations at all. Let them run `middle-only-row`, where row 2 is empty.
- **Treating any reservation as a blocked row.** Ask whether seat 1 or seat 10 is in any set. Let them run `edge-seats-only`.

## Prerequisites

- Arrays and dictionaries (hash maps) for grouping items by a key.
- Reading a bit in an integer to mark a seat as taken, at least as an idea.
