## Pattern

One pass that checks each item by a rule, with a set to keep each passing item once, then a sort.

## Key insight

A number qualifies when none of the three digits is missing from it, whatever their order and whatever else it holds. Each check looks at one number alone. Repeats need no search: a set holds each value once, so adding a number again changes nothing.

## Questions that lead there

1. Show `question`. Which of these numbers qualify? What rules out 13?
2. Does it matter in which order the three digits come? Does it matter what other digits are there?
3. How would you look for a digit in a number? What does writing the number as text give you?
4. A number can be in the list twice. With the kept numbers in a plain list, how do you avoid adding it again?
5. Show `scan-kept`, then step through it. Before each step, ask how many kept numbers will be compared.
6. Suppose 100,000 different numbers all pass. How many comparisons does the last one need?
7. Do you need to know where the earlier copy is, or only that it is there? What holds each value once?
8. Show `check`, then step through it. Before each step, ask which digit will be crossed out, and whether `found` will change.
9. In what order must the answer come? When is the best time to put it in order?

## Traps

- **Keeping a number with any one of the digits.** Ask whether 14 has a 2. Let them run `any-digit-trap`.
- **Looking for 123 side by side.** Ask whether 321 qualifies. Let them run `example-1`.
- **Counting digits that are 1, 2 or 3.** Ask how many such digits 113 has, and which one is missing. Let them run `never-all-three`.
- **Returning repeats.** Let them run `all-equal`.
- **Comparing only with the last number kept.** Ask what happens when another number came between the two copies. Let them run `example-4`.
- **Forgetting to sort.** Let them run `example-3`.
- **Sorting as text in JavaScript.** Ask which comes first as text, 321 or 123000000. Let them run `wide-gaps`.

## Prerequisites

- Turning a number into text and looking for a character in it.
- A set: it holds each value once and says quickly whether a value is in it.
- Calling the language's own sort.
