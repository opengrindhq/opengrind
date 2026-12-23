## Pattern

Keep the people for whom something never happened in any of their rows: find each group's highest and lowest value, flag the rows that hit one, then keep the people who have rows and no flag.

## Key insight

"In every exam they sat" is a rule about all of a pupil's rows, so no single row can prove it. Turn it round: one sitting with the highest or lowest mark is enough to put a pupil out. Find each exam's two marks, compare every sitting with its own exam's marks, and list the pupils who were flagged. Then keep the pupils who sat something and are not on that list.

## Questions that lead there

1. Two exams and seven sittings: which pupils have the highest mark in ART1, and who sat nothing? (picture: meet)
2. Before you can judge a mark, what do you need to know about its exam? How would you get that as one row for each exam? (picture: extremes)
3. How do you put those two marks beside every sitting? What has to match? (picture: own-exam)
4. Cleo has 70 in ART1, and 70 is the highest mark in GEO1. Should Cleo be flagged? (picture: own-exam)
5. Asha and Bram both have the highest mark. If you sort the exam and take the first row, who is missed? (picture: shared-top)
6. GEO1 has two sittings. Who is the highest there, who is the lowest, and is anyone left? (picture: small-exams)
7. Bea is the only pupil in DRAMA1. Which of the two marks does Bea have? (picture: lone-sitting)
8. Dina is between the two marks in ART1. Is that enough to keep Dina? (picture: whole-pupil)
9. Which is easier to show with one row: that a pupil was never flagged, or that a pupil was flagged once? So which list do you build? (picture: whole-pupil)
10. Faye sat nothing. Is Faye on the flagged list? Should Faye be returned? (picture: two-tests)

## Traps

- **One row for a shared mark.** The query sorts each exam and takes one row from each end, so a pupil who shares the highest mark is missed. Ask: "Who else has that same mark?" Let them run `tied-highest`.
- **Small exams skipped.** The query looks only at exams with three or more sittings. Ask: "In an exam with two sittings, who is the highest and who is the lowest?" Let them run `two-only`.
- **One middle mark is enough.** The query keeps sittings between the two marks and lists their pupils. Ask: "What about the other exam Dina sat?" Let them run `middle-then-top`.
- **Marks from another exam.** The query compares a mark with the highest and lowest marks of all exams at once. Ask: "Which exam is that highest mark from, and which exam is this sitting from?" Let them run `middle-then-top`.
- **Pupils who sat nothing.** The query keeps everyone who was never flagged. Ask: "Could a pupil with no sittings ever be flagged?" Let them run `sat-nothing`.

## Prerequisites

- Grouping rows and taking the highest and lowest value of each group.
- Joining two tables on a shared column.
- Naming a step of a query so a later step can read it.
- Asking whether another query finds any row, or none.
