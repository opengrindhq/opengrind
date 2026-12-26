## Pattern

A stack for nested text: read it once, left to right, and keep the lists that are still open.

## Key insight

The last list opened is always the first to close. So the list on top of the stack is the one the next item goes into, and the one the next closing bracket ends.

## Questions that lead there

1. Show `question`. Which boxes sit directly under the outer list? How does the text show that?
2. Which of the commas separate items of the outer list?
3. How could a program tell those commas from the others? Show `outer-commas`, then step through it.
4. What is each piece? What could parse it? Show `pieces`, then step through it.
5. How many times do we scan an integer that sits inside five lists?
6. Suppose we read the text only once. When an item arrives, which list does it go into?
7. When a closing bracket comes, which of the open lists does it end? What keeps the lists in that order?
8. Show `open-lists`, then step to where the inner list closes. Ask where that list goes before showing the step.
9. The next comma comes right after a closing bracket. What should it add?
10. What happens at the last closing bracket, when no list is below?

## Traps

- **Dropping the minus sign.** Ask what the minus sign belongs to. Let them run `negatives-trap`.
- **Cutting at every comma.** Ask whether a comma inside an inner list separates items of the outer one. Let them run `nested-trap`.
- **Adding a number at every comma.** Ask what stands before a comma that follows a closing bracket. Let them run `example-4`.
- **Reading the empty list as one item.** Ask how many items stand between two brackets with nothing in them. Let them run `empty-list`.
- **Expecting a bracket.** Ask which list is open when the whole text is one integer. Let them run `example-1`.

## Prerequisites

- Reading a string one character at a time, and turning digits into an integer.
- A stack: the last thing put on is the first taken off.
- A function that calls itself, for the first approach.
