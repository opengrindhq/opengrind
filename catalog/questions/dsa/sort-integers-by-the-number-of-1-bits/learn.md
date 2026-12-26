## Pattern

Sort by a key with two parts: the count of 1 bits, then the value itself.

## Key insight

The order has a main rule and a rule for ties, and one sort can follow both. Compare the counts of 1 bits first. Compare the values only when the counts are equal. A sort by the count alone has no reason to put tied values in order.

## Questions that lead there

1. Show `question`. Which number has the most 1 bits, and where must it go?
2. Why does 12 come before 7, when 12 is larger?
3. What would you get by sorting on the count of 1 bits and nothing else? Show `count-only`, then step through it.
4. Look at its last step. Which number is in the right place, and which four are not settled?
5. What does the question say about numbers with equal counts?
6. Can one sort compare two numbers by two things? Which one should it look at first?
7. Show `two-part-key`, then step through it. For each new number, which part of the key decides?
8. When can two entries of the list have exactly the same key? Does their order matter?

## Traps

- **Sorting by the count alone.** Ask what decides between 6 and 5, which have two 1 bits each. Let them run `tie-order-trap`.
- **Using the length of the binary form.** Ask how many digits 8 and 7 have in binary, and how many of those digits are 1. Let them run `length-trap`.
- **Dropping copies.** Collecting the values in a set loses repeats. Ask how long the answer must be. Let them run `duplicate-counts`.

## Prerequisites

- Binary numbers, and what a 1 bit is.
- Sorting a list with a key or a comparison function.
