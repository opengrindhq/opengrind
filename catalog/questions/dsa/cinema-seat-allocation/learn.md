## Pattern

Most of a huge input is untouched and all alike. Count that part with one multiplication, and look closely only at the places a hash map says were touched.

## Key insight

An empty row always seats two groups, so nobody has to visit it. Only a row with a reservation needs a look, and there are at most as many of those as reservations.

## Questions that lead there

1. Show `question`. Which seats may a group take? Which of those sets overlap?
2. What is the most groups one row can seat, and which sets do they take?
3. Seats 3 and 8 of a row are taken. Can anyone still sit there?
4. How would you get the answer for the whole hall with no cleverness? Show `every-row`, then step through it.
5. Compare rows 2 and 4 in that picture. What did we learn by looking at them?
6. The hall can have a billion rows, with at most 10,000 reservations. How many rows can have a taken seat?
7. How do you find those rows without walking the hall? Show `note-rows`, then step through it.
8. How many rows are empty, and what do they add to the total? Show the start of `touched-rows`, then step through it.
9. Each row has only ten seats. How could one integer hold which are taken?

## Traps

- **Dropping the middle set.** Ask: "Seats 3 and 8 are taken. Which four seats in a line are free?" Let them run `middle-only-row`.
- **Adding one for every free set.** With all three free, that gives three groups, and they share seats. Let them run `edge-seats-only`.
- **Treating any reservation as a blocked row.** Ask which set seat 1 or seat 10 is in. Let them run `edge-seats-only`.
- **Counting reservations instead of different rows.** Two taken seats in one row still touch only one row. Let them run `middle-only-row`.
- **Forgetting the empty rows.** Ask who adds them to the total. Let them run `middle-only-row`, where row 2 is empty.
- **Walking every row.** It gives the right answer, but not in time. Let them run `wide-gap`.

## Prerequisites

- Hash maps, for keeping something for each key.
- Setting and testing a bit in an integer. A set of seat numbers does the same job if bits are new.
