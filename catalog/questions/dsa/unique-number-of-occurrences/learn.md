## Pattern

Count each value in a map, then compare the counts and forget the values.

## Key insight

The question is about the counts, not the values. One walk over the list gives every count. Putting the counts in a set then shows whether two were equal: the set comes out smaller.

## Questions that lead there

1. Show `question`. How many times does each value appear? Which two values make the answer `false`?
2. How would you count one value with no cleverness at all? Show `scan-each-value`, then step through it.
3. How many numbers get read if all 1,000 numbers are different?
4. What would change if equal values stood side by side? Show `sorted-runs`, then step through it.
5. Where does the last run end, and what tells you so?
6. Read the list only once. What must you keep so each number can add to its own count? Show `count-once`, then step through it.
7. Once the counts are done, do the values still matter?
8. How could you spot two equal counts without comparing every pair? Show `check-counts`, then step through it.
9. If the set is as big as the number of counts, what do you know?

## Traps

- **Checking for repeated values.** A value may repeat as often as it likes. Ask what the statement compares. Let them run `repeats-distinct-counts-trap`.
- **Using the value as a position in an array.** Ask what Python does with position -1. Let them run `negative-wrap-trap`.
- **Losing the last run after sorting.** Ask what closes a run when no value comes after it. Let them run `example-2`.
- **Comparing only counts that sit next to each other.** Ask whether equal counts must be neighbours. Let them run `equal-counts-apart`.

## Prerequisites

- Reading and updating a map from a key to a number.
- What a set keeps when the same item is added twice.
