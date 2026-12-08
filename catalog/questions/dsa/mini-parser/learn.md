## Pattern

Read a nested text once, left to right, keeping track of the lists that are still open.

## Key insight

A closing bracket always finishes the most recently opened list, so the open lists form a last-in, first-out order. Keeping them in that order is all the state the reader needs, and each character is read once.

## Questions that lead there

1. What does an opening bracket mean for the list that follows it? What does a closing bracket mean?
2. When you reach a closing bracket, which list is it closing?
3. Where does a number that is still being read go, and when is it finished?
4. What should you return when the whole text is just a number with no brackets?
5. How much state does the reader need at any moment, and in what order?

## Traps

- **Dropping the minus sign.** Ask what a minus sign does to the value of a number. Let them run `negatives-trap`.
- **Cutting at every comma.** Ask whether a comma inside an inner list separates items of the outer list. Let them run `nested-trap`.
- **Forgetting the empty list.** Ask what the text inside `[]` contains. Let them run `empty-list`.

## Prerequisites

- Reading a string one character at a time, and building numbers from digits.
- Nested lists, and the idea of a list that holds other lists.
