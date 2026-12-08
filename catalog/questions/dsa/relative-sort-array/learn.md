## Pattern

Reorder a list by a given order for some values, then sort the rest, using a small value range.

## Key insight

When values come from a small known range, you do not need to compare them. Count each value once, then write the values out in the order you want. The order given by the second list and the ascending order for the rest are both just walks over that count.

## Questions that lead there

1. What decides where one copy of a value goes in the answer? Does it depend on the other copies?
2. If arr1 has five 2s and arr2 says 2 comes first, how many 2s must the answer start with?
3. Once the values from arr2 are written out, what is left to write, and in what order?
4. How many possible values are there? Could you keep one number for each of them?

## Traps

- **Leftover values in input order.** Ask what order the task wants for values that are not in arr2. Let them run `leftover-unsorted`.
- **Writing a matched value once.** Ask how many copies of each value the answer should have. Let them run `repeated-matches`.
- **Missing the top of the range.** Values go up to 1000 inclusive. Ask whether the final walk reaches it. Let them run `leftover-at-top`.

## Prerequisites

- Sorting a list with a custom key.
- Counting occurrences with a table indexed by value.
