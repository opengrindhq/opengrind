## Pattern

Group by key with a hash map: one running total for each degree, then sort the degrees for the output.

## Key insight

The degree itself says which total a coefficient belongs to. Store each total under its degree, and no search is needed.

## Questions that lead there

1. Show `question`. Which terms can be added together, and which can never be?
2. Take one term. How would you find out whether its degree has come before, with no cleverness? Show `search`, then step through it.
3. In the grid, which terms had to read the whole list? What does that cost when every degree is different?
4. What do we know about a term that could take us straight to its total?
5. What should we start from when a degree has no total yet? Show `add-up`, then step through it.
6. When a total reaches zero halfway through, can we be sure that degree is gone?
7. After the last term, are the totals in the order the answer needs? Show `write-out`, then step through it.
8. Which part of the work takes the most time now: the adding or the sorting?

## Traps

- **Keeping a total of zero.** Ask: "What is left of 3x² and -3x²?" Let them run `cancel-trap`.
- **Replacing instead of adding.** Ask: "The degree already has a total. Where does it go?" Let them run `same-degree-all`.
- **Dropping degree 0.** A check for a zero degree, in place of a zero total, loses the plain number. Let them run `example-3`.
- **Returning the degrees in the order they came.** Ask what order the answer needs. Let them run `unsorted-input`.
- **Sorting numbers as text.** In JavaScript, a sort with no compare function puts 100000 before 99999, so reversing it gives the wrong order. Let them run `value-limit-pair`.
- **A 32-bit total.** Ask how large one total can get. Let them run `overflow-row`.

## Prerequisites

- Reading two arrays side by side in one loop.
- A hash map: storing a number under a key and looking it up.
- Sorting a list of numbers.
