## Pattern

A string that must match its own mirror image, with a twist: each digit matches a partner, not itself.

## Key insight

Turning the number reverses it and swaps each digit for its partner. So you do not need to build the turned string. Check that each digit's partner sits at the opposite end, working inward.

## Questions that lead there

1. What happens to the first digit when the number is turned over? Where does it end up?
2. Which digits can be turned at all? Which can only match themselves?
3. A digit at one end must match a digit at the other end. How do you find the other end?
4. What happens to a digit in the very middle of an odd-length number?
5. Do you need to build the whole turned string to answer this?
6. What about a digit that turns into a different digit: does it have to match itself?

## Traps

- **Ignoring the middle digit** (`single-two`). Ask: "A single digit in the middle still has to turn into a valid digit. Does it?"
- **Accepting any valid digit** (`digits-only-trap`). Ask: "Both digits are allowed, but do they match each other?"
- **Treating 6 and 9 as fixed** (`self-map-trap`). Ask what a 6 looks like once it is turned over.
- **A lone digit** (`lone-nine`). Ask: "Does a single 9 turn into itself?"

## Prerequisites

- Walking a string from both ends with two indices.
- Looking up a digit in a small table.
