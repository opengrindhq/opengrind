## Pattern

Counting the different values in each group, when the same value shows up many times and some values are missing.

## Key insight

A group can hold the same subject many times, in many rows and many departments. Count each subject once per tutor, not each row. An empty subject is not a subject, so it must not be counted at all.

## Questions that lead there

1. Take Omar in the example. How many listings does he have, and how many different subjects does he teach?
2. Ines teaches Algebra in two departments. Why is that one subject and not two?
3. In the same-subject-two-depts dataset, Ruth teaches Biology in two departments. What would you get if you counted her departments, and why is that not the same question?
4. Which tutor in the example has only one listing, and what does your query give for that tutor?
5. In the null dataset, what should a tutor show whose listings all have no subject?
6. If you list each tutor's subjects once each, how many rows are left for each tutor?
7. Does a listing with no subject take a place in your count, or should it?

## Traps

- **Counting every listing.** They count rows, so Omar gets 3. Ask: "How many subjects does Omar teach?" Let them run `many-rows-one-subject`.
- **Counting by department.** Ruth's two Biology listings sit in different departments, so a department count gives her 2 instead of 1. Ask: "Is a department the same thing as a subject?" Let them run `same-subject-two-depts`.
- **Counting the missing subject.** A NULL becomes a subject of its own. Ask: "Is a listing with no subject taught anything?" Let them run `null-subject`.
- **Dropping a tutor with only missing subjects.** Bea disappears from the result. Ask: "Does Bea still have listings in the table?" Let them run `null-subject`.

## Prerequisites

- Grouping rows by one column.
- Counting with COUNT, and knowing what it does with empty values.
- Reading a table where one column can be empty.
- Seeing that repeated values in a group should count once.
