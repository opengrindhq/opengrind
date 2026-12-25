## Pattern

Walk a run-length encoded string without writing it out. Keep the current run and how many of its copies are left.

## Key insight

The copies of a letter are all the same, so a number can stand for them. Taking a copy makes that number one smaller. A run at 0 left is used up, and both methods pass it before they do anything else.

## Questions that lead there

1. Show `question`. What is the original string? What should each call return, and what does the last one return?
2. What is the plainest way to make `next` easy? Show `expand-all`, then step through it.
3. How many letters did that store? What if one count were a billion?
4. The copies of a letter are all the same. What could you store in place of them?
5. In `a10b1`, where does the count of `a` end? How can you tell? Show `read-count`, then step through it.
6. What if you take only one digit? Show `one-digit-trap`, then step through it. What does the second step read as a letter?
7. What must the iterator remember between two calls?
8. Show `count-down`, then step through it. Stop after the third `m`. How many copies are left, and which run is current?
9. Step once more. What did `next` have to do before it could take a `k`?
10. Why is it safe to pass a run at 0 left?
11. What if `has_next` only checks that some run is current? Show `has-next-trap`, then step through it. What should `has_next` say?
12. What does the space depend on: the counts, or the length of the compressed string?

## Traps

- **Taking one digit as the count.** Ask what comes after the 1 in a10b1. Let them run `trap-multi-digit`.
- **A has_next that ignores the copies left.** Ask how many copies the current run has after its last one is taken. Let them run `trap-has-next-after-end`.
- **Returning the last letter again at the end.** Ask what next returns when no run is left. Let them run `trap-next-past-end`.
- **Storing one count per letter.** Ask what happens to the order when a letter comes back later. Let them run `example-2`.

## Prerequisites

- Reading the digits of a number out of a string.
- A list, and an index into it.
- Writing a class that remembers its state between calls.
