## Pattern

Parse nested groups with a stack. Each open bracket opens a new level of totals, and each close folds that level into the one below.

## Key insight

A group's totals only change once, when the group closes: they are multiplied by the count after its closing bracket. So you never need to know the count of a group while you are still inside it.

## Questions that lead there

1. Take the formula `H2O`. How do you read one name and its count?
2. What happens to the counts inside a pair of brackets when you reach the closing bracket?
3. The count after the closing bracket applies to everything inside. How many copies of the inside are there?
4. What if the brackets are nested? Which group closes first?
5. Where should the totals of a closed group go?
6. At the end, which table holds the answer, and what order must the names be in?

## Traps

- **Ignoring the count after a bracket.** Ask: "How many copies of the group does that 2 mean?" Let them run `group-with-multiplier`.
- **Listing names in the order they appear.** Ask: "Which sorts first, B or Al?" Let them run `sorted-order-trap`.
- **Reading a name as at most two letters.** Ask: "How many lowercase letters can follow the capital?" Let them run `three-letter-name`.
- **Writing a count of 1.** Ask: "What does the output look like when a name appears once?" Let them run `single-letter`.

## Prerequisites

- Stacks and push and pop.
- Reading numbers from a string one digit at a time.
- Sorting strings and merging counts in a map.
