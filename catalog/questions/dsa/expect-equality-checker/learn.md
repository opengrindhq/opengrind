## Pattern

A small class that holds one value and answers questions about it. Each method makes one comparison and has a fixed reply for each outcome.

## Key insight

Two integers are either the same or different, and there are two methods, so there are only four cases. The checker holds one value and no call changes it. In each case one method passes and the other fails. A failure message says what was found: `to_be` fails because the values differ, so it says "Not Equal". `not_to_be` fails because they are the same, so it says "Equal".

## Questions that lead there

1. Show `question`. The checker holds 7. What should each of the four calls return?
2. What must the checker remember after it is made? Does any later call change that?
3. In a test library, a failed check raises an error. Where would that error have to stop, so that the caller gets text? Show `raise-path`, then step through it.
4. The caller only wants the message. What could the method do instead of raising it?
5. When `to_be` fails, what is true about the two values? And when `not_to_be` fails?
6. How many different cases can a call land in? Show `four-cases`, then step through it.
7. In each column of that table, how do the two methods compare?
8. Someone gives `to_be` the message "Equal". What does the caller read when 3 is checked against -3? Show `swapped`, then step through it.

## Traps

- **Returning false on a failure.** A plain comparison gives false, but a failed check must return its message. Ask what the caller should get back when `to_be` fails. Let them run `trap-to-be-fails`.
- **Copying the message along with the method.** `not_to_be` is written by copying `to_be` and flipping the comparison, and the message stays "Not Equal". Ask what `not_to_be` found when it failed. Let them run `trap-not-to-be-fails`.
- **Swapping the two messages.** Each message is read as the name of its own method, not as what was found. Ask what `to_be` found when it failed. Let them run `trap-messages-not-swapped`.
- **Comparing objects instead of numbers.** In Python, is asks whether two names point at one object. Small numbers are shared, so it seems to work. Ask whether two equal large numbers must be one object. Let them run `trap-big-equal-values`.

## Prerequisites

- Writing a class with a constructor and a field in your language.
- How your language compares two integers.
- How an error is raised with a message, and how a caller catches it and reads the message.
