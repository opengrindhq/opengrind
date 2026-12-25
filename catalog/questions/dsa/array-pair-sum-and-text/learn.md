## Pattern

A small class design: keep the array the constructor gets, and write methods that only read it.

## Key insight

The stored array never changes, so every call gives the same answer whatever came before it. The sum is the total of one array plus the total of the other. A comma belongs to the gap between two neighbouring values, so one value and no values need no special case.

## Questions that lead there

1. Show `question`. What does the instance need to remember from its constructor?
2. What would happen if `add` put the other values into the stored array? Show `extended`, then step to the first `add`. Is the sum right?
3. Step to the second `add`. What should it return, and which value was counted twice?
4. How can you get the sum of both arrays without writing to either? Show `fresh`, then step through the adds.
5. Step to the `add` with an empty array. What does an empty array total?
6. Now the text. What if you write a comma after every value? Show `comma-after`, then add the commas. How many are extra in each row?
7. Add the cut. What does it take from the row with no values?
8. How many commas do three values need? Two? One? None? Where exactly do they stand?
9. Show `between`, then add the commas. Why is there nothing to cut?
10. What does your language offer for writing values with a separator in each gap?
11. What do `add` and `to_string` cost?

## Traps

- **Growing the stored array inside an add.** The first sum is right, and later ones count the other values again. Ask: "What does the instance hold after one add?" Let them run `repeat-adds-unchanged`.
- **Cutting the last character.** With no values, the cut takes the opening bracket. Ask: "What is the last character when the array is empty?" Let them run `empty-plus-empty`.
- **A space after each comma.** Many languages print lists that way. Ask them to read their text one character at a time after the first comma. Let them run `negatives-print`.
- **Counting only one array.** Ask: "Whose values does the sum count?" Let them run `self-add`.

## Prerequisites

- Writing a class with a constructor, a field and methods.
- Turning a number into text, negative ones included.
- Totalling an array in one pass.
