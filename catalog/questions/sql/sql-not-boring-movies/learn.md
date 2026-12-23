## Pattern

Keeping rows that pass several tests, where one test has no answer for a missing value, then sorting what is left. The running example is five films. Lantern's blurb is Boring, Paper Kites' is boring, Glass House's is Not boring at all, Tin Soldier has none, and Harbour has an even id.

## Key insight

Comparing a missing blurb with a word gives NULL, not true or false, and `WHERE` keeps only the rows where the test is true. So a missing blurb needs a test of its own, joined to the word test with `OR`. Brackets keep that pair together, because `AND` is worked out before `OR`.

## Questions that lead there

1. Read the five films (picture: wanted). Which of them belong in the result, and which rule sends each of the others out?
2. Divide each id by two (picture: odd-ids). What is left over for an odd id, and what for an even one? How does that become a test?
3. Lantern's blurb is Boring, with a capital (picture: capitals). Does it stay? Which of the two tests agrees with you, and what does that test do with Not boring at all?
4. Tin Soldier has no blurb (picture: no-blurb). What does the word test give for it: true, false or neither? What does `WHERE` do with that row, and how can we get it back?
5. Now join all three tests (picture: brackets). `AND` is worked out before `OR`. What happens to Harbour if we write no brackets?
6. Three films are left (picture: order). Two of them have the same rating. Which one comes first, and what makes sure of it?

## Traps

- **Dropping films with no blurb.** They write only the word test, which gives NULL for a missing blurb. Ask: "What does your test give when there is no blurb, and does `WHERE` keep that row?" Let them run `null-blurb`.
- **Leaving out the brackets.** The odd-id test then covers only the films with no blurb. Ask: "Which test is an even film with a good blurb passing?" Let them run `even-ids-only`.
- **Ignoring capitals.** In SQLite, a `LIKE` test takes Boring for boring. Ask: "Is Boring the same word as boring under the rules here?" Let them run `case-variant`.
- **Forgetting the odd-id rule.** Films with even ids come back too. Ask: "Is there an even id in your result, and should it be there?" Let them run `even-ids-only`.
- **Breaking ties the wrong way.** They put `DESC` on both sort columns. Ask: "When two films share a rating, which one should come first?" Let them run `tied-ratings`.

## Prerequisites

- Keeping rows with `WHERE`, `AND` and `OR`.
- Knowing that NULL means there is no value.
- Sorting by more than one column.
