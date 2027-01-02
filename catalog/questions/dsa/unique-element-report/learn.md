## Pattern

Keep one copy of each value in a hash set, then sort the values that are left.

## Key insight

A set never stores the same value twice. Add every number, and the repeats disappear without any searching. The set gives no order, so the sort comes after it.

## Questions that lead there

1. Show `question`. Why is the first number of the report 4, and why does 4 appear again later?
2. How would you build this by hand, keeping a second list of the values found so far?
3. What must you check before adding a number to that list? How much of the list do you read to check it?
4. What does that come to when all 100,000 numbers are different?
5. Which container can tell you at once whether a value is already in it?
6. Show `gather`, then step through it. What changes in the set when a repeat arrives?
7. At the end, why do the numbers with no cross match the set exactly?
8. The set has the right values. What does the report still need? Show `finish`, then step through it.
9. What if we kept the values in the order they were first seen? Show `first-seen`, then step through it.
10. Which part costs the most when every value is different? And when there are only seven different values?

## Traps

- **Skipping the sort.** Ask: "Which value must come right after the count?" Let them run `first-seen-trap`.
- **Counting every number.** Ask: "Does a repeat add to the count?" Let them run `two-zeros`.
- **Searching a plain list for each number.** Ask how long that list is when nothing repeats. Let them run `distinct-large`.
- **Sorting numbers as text in JavaScript.** A plain `sort()` puts -1 before -10. Let them run `negatives-and-zero`.

## Prerequisites

- Lists and a single pass over them.
- Sets: adding a value, and asking whether a value is in it.
- Sorting a list of numbers, and that it costs O(n log n).
