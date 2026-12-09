## Pattern

A small class that remembers one value and answers questions about it. Each method is one comparison plus a fixed reply for when the check fails.

## Key insight

The object only needs the value it was built with, and no call changes it. `to_be` and `not_to_be` are exact opposites: for the same `other`, one passes and the other fails. Each failure message describes what was found: `to_be` fails because the values differ, so it says "Not Equal"; `not_to_be` fails because they match, so it says "Equal".

## Questions that lead there

1. What does the checker have to remember after the constructor returns?
2. Does any call to `to_be` or `not_to_be` need to change what it remembers?
3. When `to_be` fails, what is true about the two values?
4. And when `not_to_be` fails, what is true about them?
5. So which message belongs to which method, and what does a passing call give back?
6. How should the two integers be compared so that equal values always count as equal, however large they are?

## Traps

- **Returning false on a failure.** A plain comparison gives false, but a failed check must give its message. Ask what the caller should get back when to_be fails. Run `trap-to-be-fails`.
- **Copying the message along with the method.** not_to_be is written by copying to_be and flipping the comparison, and the message stays "Not Equal". Ask why not_to_be fails and what its message should say. Run `trap-not-to-be-fails`.
- **Swapping the two messages.** Each method is given the message that names its own check rather than what was found. Ask what to_be found when it failed. Run `trap-messages-not-swapped`.
- **Comparing identity instead of value.** In Python, is asks whether two names point at the same object. Small integers are shared, so it seems to work. Ask whether is compares values or something else. Run `trap-big-equal-values`.

## Prerequisites

- Writing a class with a constructor and fields in your language.
- How your language compares two integers for equality, and how that differs from comparing object identity.
- How errors are raised with a message, and how a caller reads that message.
