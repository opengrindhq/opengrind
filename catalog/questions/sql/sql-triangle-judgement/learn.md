## Pattern

A Yes or No for every row, decided from that row's own numbers: one expression whose tests must all be true, and one answer for everything else.

## Key insight

The longest stick decides, because the other two must reach past each other to close the shape. It can be in any column, so give each side the same test: strictly less than the other two added together. All three tests must be true. A side level with the other two together fails, and equal sides pass. A side of 0 always fails too, because each of the other two would have to be shorter than the other.

## Questions that lead there

1. Here are five kits. Which of them do you think can close into a triangle? (picture: meet)
2. Lay kit 2's 9 cm stick flat and join the other two at its ends. Do they meet? (picture: lay-flat)
3. In kit 3 the sticks are 2, 4 and 6. Where do the two short ones meet, and is that shape a triangle? (picture: lay-flat)
4. Suppose we test only whether side_a is less than the other two together. What does kit 2 get, and what should it get? (picture: one-test)
5. Which column holds the longest side in each kit? So how many sides need a test? (picture: one-test)
6. Take the three tests one at a time. Which kit does each one catch? (picture: three-tests)
7. How many of the tests must be true for a Yes? What would the answers be if one were enough? (picture: and-or)
8. Would less than or equal give the same answers? Try kits 3 and 4. (picture: level)
9. If every side must also be above 0, which of those two kits is put right? (picture: level)
10. Take a kit with a side of 0. What do the strict tests ask of its other two sides, and can both be true? (picture: zero-side)
11. Read the final rows aloud. Why do the kits that fail still have a row? (picture: answer)
12. If you could pick out the longest side of each kit, how many tests would you need? (picture: longest-only)

## Traps

- **Testing one side.** Only side_a is compared with the other two, so a longest side in another column goes unseen. Ask: "Which column holds the longest side of kit 2, and does your test look at it?" Let them run `longest-in-each-column`.
- **Asking for one true test.** The tests are joined with OR, and with no zero side some test is always true. Ask: "In a kit with sides 0, 5 and 5, which two sides add up to more than the third, and is that enough?" Let them run `zero-side`.
- **Letting a level kit in.** The tests use less than or equal, so a side equal to the other two together passes. Ask: "Sticks of 1 and 2 against a stick of 3: do they close a shape, or lie flat on it?" Let them run `sum-exact-sides`.
- **Rejecting equal sides.** The query also asks for three different lengths. Ask: "Does anything in the rule say the sides must be different?" Let them run `all-equal-sides`.

## Prerequisites

- Selecting columns from one table and naming a new column.
- Writing a CASE expression that returns one of two words for each row.
- Joining tests with AND and OR.
- The difference between less than, and less than or equal.
