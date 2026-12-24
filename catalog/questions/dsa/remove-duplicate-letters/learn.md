## Pattern

A monotonic stack that asks before it pops: keep the best answer so far, and let a new letter take a bigger one off the end only if that one can come back.

## Key insight

A bigger letter in front of a smaller one should go, but only while a copy of it is still ahead. With no copy ahead it must stay, because the answer needs every letter. The last position of each letter answers that question in one lookup.

## Questions that lead there

1. Show `question`. How many letters will the answer have? Which letter has to come last, and why?
2. Two results are equally long. How do you tell which comes first in the dictionary?
3. What is the simplest way to find the first one? Show `orders`, then step through it.
4. How many orders are there for 4 different letters? For 26?
5. You have kept `c` and `d`, and an `a` arrives. What would you like to do with the `d`? When is that allowed?
6. How can you know, in one lookup, that a letter will come again?
7. Can one new letter take off more than one? Show `one-pass`, and step to where `a` takes the front place.
8. Later `b` arrives and `d` is on top. Why does the `d` stay this time? Step on and check.
9. A letter arrives that is on the stack already. Why is the copy you have at least as good?
10. What goes wrong if you never look ahead? Show `lost-letters`, then step through it.
11. How many times can one letter of the string be added and taken off?

## Traps

- **Keeping the first copy of each letter.** Ask: "Could the first `d` be dropped and the answer still contain every letter?" Let them run `first-copy-kept`.
- **Taking off a bigger letter without looking ahead.** Ask: "If the `b` goes here, does a `b` ever come again?" Let them run `pop-drops-letters`.
- **Taking off only one letter.** Ask: "The `d` is gone. Is the new end of the answer still bigger than `a`?" Let them run `mid-repeat`.
- **Adding a letter that is there already.** Ask: "What should the second `a` do?" Let them run `double-letter`.

## Prerequisites

- A stack: adding, taking off and looking at one end.
- Recording the last position of each letter in one pass.
