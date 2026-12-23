## Pattern

A label for each row of a parent-child table, when the label depends on other rows that point at it. Shrink those rows to one count for each parent, attach the counts, then label.

## Key insight

A section's kind needs two facts. Whether anything is above it is in its own row. Whether anything is inside it is in other rows, the ones that name it as their parent. Count those rows for each parent before joining, so no section repeats, and test for the top first.

## Questions that lead there

1. Read the five rows. Which sections have nothing above them, and which sections sit inside Choir? (picture: shape)
2. Is anything inside Basses? Which row told you, and was it the row of Basses? (picture: two-facts)
3. Stage Crew has nothing above it and nothing inside it. Which kind does the statement give it? (picture: two-facts)
4. Join each section to its children. How many rows does Choir fill, and how many should it have? (picture: repeats)
5. We don't need the children's names. What one number for each parent would be enough, and how do you get it? (picture: count-kids)
6. Which rows have no parent to count towards, and what happens to them? (picture: count-kids)
7. The counts have no row for Altos. What must the join do so that Altos stays, and what does Altos get for its count? (picture: attach)
8. Both facts are in one row now. In what order would you test them, and what is left at the end? (picture: label)
9. What label does Stage Crew get if the test for a leaf runs first? (picture: test-order)
10. Someone looks for each id in the list of all parents. That list holds a NULL. What does the test give for Altos? (picture: null-list)
11. Read the final rows aloud. Does each section appear once, in id order? (picture: answer)

## Traps

- **Joining to the children.** The parent comes back once for each child. Ask: "How many rows come back for a section with three children?" Let them run `several-leaves`.
- **Testing for a leaf first.** A lone section is labelled Leaf before the test for the top runs. Ask: "Which test runs first, and what does a section with nothing above and nothing inside get?" Let them run `lone-root`.
- **Looking in a list that holds a NULL.** Every leaf comes back as Inner, because the test for "not in the list" is never true. Ask: "What does a test against a list give when the list contains a NULL?" Let them run `every-kind`.

## Prerequisites

- Grouping rows and counting each group.
- Joining a table to a subquery, and what each kind of join does with a row that has no match.
- A CASE with more than one test, which stops at the first true one.
- NULL: a comparison with it is never true.
