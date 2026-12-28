## Pattern

Keep the answer up to date: a second hash map from a number of copies to how many numbers have exactly that many.

## Key insight

One call changes one number by one copy. So that number leaves one entry of the second map and joins the one beside it, and no other entry can change. A question then reads a single entry.

## Questions that lead there

1. Show `question`. After the three adds, how many copies does each number have? Why is the first question true?
2. What is the least you could store and still answer every question correctly?
3. How would you answer a question from that? Show `scan`, then step through it.
4. What does one question cost with 50,000 different numbers? What about 50,000 questions?
5. A question gives you a number of copies. Does it ask which number has that many?
6. So what single fact, kept for each number of copies, would answer it at once?
7. Now 7 goes from two copies to three. Which of those facts change, and why can't any other? Show `levels`, then step through it.
8. What is different when a number gets its first copy, or loses its last one?
9. What happens if an add raises the new entry and does nothing else? Show `old-count-stays`, then step through it.
10. An entry has dropped to zero but is still in the map. What must a question check?

## Traps

- **Never lowering the old entry.** The number is then counted at two places at once. Let them run `trap-old-count-stays`.
- **Checking that the entry exists.** An entry that dropped to zero is still in the map. Let them run `drops-back-down`.
- **Deleting a number that isn't there.** Its count goes below zero, so a later add only brings it back to zero. Let them run `delete-missing-then-add`.
- **Dropping a number too early.** It leaves the first map when it has no copies, not when it has one. Let them run `drops-back-down`.
- **Forgetting the last copy.** When a number leaves for good, the entry for one copy still has to go down. Let them run `gone-after-delete`.

## Prerequisites

- Looking up and changing a value by its key in a hash map.
- Counting how often each value appears.
