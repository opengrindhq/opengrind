## Pattern

Dynamic programming over a few states: sort the records into groups that can grow in the same ways, and carry one count for each group from day to day.

## Key insight

The next day depends on two facts only: whether there has been an A, and how many L days end the record. That is two times three, so six counts replace every record.

## Questions that lead there

1. Show `question`. What breaks each of the last two records?
2. How would you count the good records with no cleverness at all? Show `all-records`, then step through it.
3. How many records is that for 40 days?
4. In the last step, compare the starts AP and PA. Which letters may follow each one, and why are they the same?
5. So what must you know about a start to say what the next day can be?
6. How many values can each of those facts take? How many groups does that make?
7. Take a record with no A that ends in one L. Which group does it move to after P? After A? After L?
8. Which groups can't take an A? Which can't take an L?
9. Show `six-counts`, then step through it. Before each step, ask what the blue box will hold.
10. Why do the six counts add up to the answer?

## Traps

- **Letting an absent day keep the run of late days going.** Ask: "Is LLAL a good record? Which group is LLA in?" Three days still pass. Let them run `four-days`.
- **Allowing two absences.** Fewer than two means at most one. Let them run `example-1`.
- **Updating the six counts in place.** Ask: "Is this count from yesterday or from today?" Let them run `example-1`.
- **Leaving out the modulo.** Ask how big the exact count gets after forty days. Let them run `forty-days`.

## Prerequisites

- A loop that builds new values from the previous ones.
- Taking a sum modulo a number as you go.
