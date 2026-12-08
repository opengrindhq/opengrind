## Pattern

Index arithmetic on a string, where a position past the end wraps around to the start.

## Key insight

Rotating by a full length does nothing, so only the remainder of D after dividing by the length counts. A right rotation by some amount is the left rotation by the length minus that amount, so one cut point drives both answers.

## Questions that lead there

1. What does a left rotation by one letter do to the first letter?
2. If you rotate by the full length, what does the string look like?
3. So how much of D really matters?
4. Where does the cut fall for the right rotation, and how far is that from the cut for the left one?

## Traps

- **Same cut both ways.** Ask which letter comes first after a right rotation. Let them run `right-direction-trap`.
- **D bigger than the string.** Ask what the cut does when it lands past the end. Let them run `wide-gap-trap`.

## Prerequisites

- Reading strings by index, and taking a part of a string.
- Remainders with the division operator.
