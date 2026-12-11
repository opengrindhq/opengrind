## Pattern

A small class design: keep the state the constructor gets, and write methods that only read it.

## Key insight

The instance's array never changes. The sum of both arrays is this array's total plus the other's total. The text puts a comma only between neighbouring values, so an empty array and a single value need no special case.

## Questions that lead there

1. What does an instance need to remember from its constructor?
2. If you add the same instance three times, should the three answers depend on each other?
3. How would you total the elements of both arrays? What does an empty array give?
4. For three values, how many commas does the text have? For one value? For none?
5. Is it easier to put a comma after every value and fix the end, or to put one only between values?
6. What does your language offer for writing values with a separator between them?

## Traps

- **A space after each comma.** Most languages print lists that way. Ask them to read their text character by character after the first comma. Run `negatives-print`.
- **Trailing comma, then cut the last character.** With no values, the cut eats the opening bracket. Ask what an empty array prints. Run `empty-plus-empty`.
- **Changing the stored array inside add.** The first sum is right; later sums count the other values again. Ask what the instance holds after one add. Run `repeat-adds-unchanged`.
- **Returning only this array's total.** Ask whose elements the sum should count. Run `self-add`.

## Prerequisites

- Writing a class with a constructor, a field and methods.
- Building text from numbers, negative ones included.
- Totalling a list in one pass.
