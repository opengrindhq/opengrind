## Pattern

Labelling each row of a parent-child table by where it sits, when the label depends on the rows that point at it.

## Key insight

A section's kind depends on two facts: whether anything sits above it, and whether anything sits inside it. Count the sections inside each parent once, attach that count to each section, and keep one row per section.

## Questions that lead there

1. In the example, which sections have nothing above them? What is in their sits_under cell?
2. How many rows name Altos as the section it sits inside? What kind does that suggest for Altos?
3. Alto Seconds holds nothing. Which rows would you look at to confirm that?
4. If you join each section to the sections inside it, how many rows come back for Altos? Now imagine a section with three sections inside it. How many rows come back for that one?
5. Could a section have nothing above it and nothing inside it? Which kind should it get, and which rule should you test first?
6. Suppose you count the sections inside each parent first. How does that count decide between Inner and Leaf?
7. The result must keep one row per section. What has to happen to the counts so that no section repeats?

## Traps

- **Joining to the children.** The parent comes back once for each child. Ask: "How many rows come back for a section with three children?" Run `several-leaves`.
- **Testing the bottom first.** A lone section is labelled Leaf before the top rule runs. Ask: "Which rule is checked first, and what kind does a section with nothing above and nothing inside get?" Run `lone-root`.
- **Assuming a short chain.** A section in the middle of a long chain has something above it and something inside it. Ask: "A section sits inside one section and holds one. What is its kind?" Run `deep-chain` to check that every middle section comes back once, as Inner.
- **Reading the rows in insertion order.** The output must follow section_id. Ask: "In what order must the rows come back?" Run `out-of-order-ids`.

## Prerequisites

- Grouping rows and counting them.
- Reading a column that holds the id of another row.
- Writing a CASE with more than one branch.
- Joining a subquery's result back to a table.
