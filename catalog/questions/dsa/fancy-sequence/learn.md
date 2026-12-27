## Pattern

A lazy update on a whole sequence: keep all the changes as one shared rule, "times this, plus that", and apply it only when a value is read.

## Key insight

Every value goes through the same changes, and any mix of adds and multiplies folds into one rule, x × mul + add. So a change edits two numbers and no values. A value appended late is stored as the number the rule turns into it: take off add, then undo mul. Under a prime modulus, undoing a multiply is itself a multiply, by the modular inverse.

## Questions that lead there

1. Show `question`. Which calls change the first two values, and why does the last read give the 9 back as it was?
2. What is the plainest way to change every value? Show `change-all`, then step to the two changes. How many writes did each one make?
3. With 50,000 values and 50,000 changes, how many writes is that?
4. Multiply by 3, then add 6. Can you write what happens to any value x as one line?
5. Now add 2 more. Which part of that line changes? And if you multiply by 5 instead, which parts change?
6. Show `one-rule`, then step to the two changes. What was written, and what was left alone?
7. Before you step to the last append: the rule is now × 3 + 6. What does the rule make of a stored 9?
8. So which number must be stored to read back as 9? Step on and check.
9. What if you stored the 9 as it came? Show `stored-as-given`, then step to its last read. Which changes reached it by mistake?
10. Say the rule is × 2 + 2 and 5 arrives. What goes wrong when you work backwards?
11. Show `undo-double` up to the doubled numbers. No two remainders are the same. Why does that mean a doubling can be undone?
12. Show the next two parts. Double 6 leaves 1. How does that give you half of 3?
13. Show `no-whole-half`, then step to the second append. What is stored, and how does the read turn it back into 5?
14. What does each call cost now, and which one costs the most?

## Traps

- **Storing a late value as it came.** The rule then applies old changes to it. Ask: "Which changes happened before this value?" Let them run `example-1`.
- **Multiplying only one part of the rule.** The added part must be multiplied too. Ask: "Was that add made before this multiply?" Let them run `example-4`.
- **Dividing with ordinary division.** It drops the fraction, so the value reads back wrong. Ask: "Is three over two a whole number?" Let them run `example-4`.
- **Forgetting the remainder after the add.** A read must take it last. Let them run `overflow-after-add`.
- **Reading past the end.** There is no such value, so the answer is minus one. Let them run `index-just-past-end`.

## Prerequisites

- Writing a class with several methods that share its fields.
- Remainders: adding and multiplying remainders gives the right remainder.
- Fast exponentiation: raising a number to a large power by squaring.
