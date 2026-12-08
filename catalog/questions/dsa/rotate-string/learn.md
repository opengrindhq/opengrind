## Pattern

Put the string next to itself, and every rotation of it shows up as a piece of the result.

## Key insight

A shift of `s` is a piece of `s + s` that starts inside the first copy and is `n` letters long. So if `goal` is a shift of `s`, it appears inside `s + s`. The lengths must match, or a longer goal can fit inside the doubled string without being a shift at all.

## Questions that lead there

1. Write out the shifts of abc. Where does each one start inside abcabc?
2. Why must the lengths match before you search?
3. If goal is a shift of s, how long is the part of s + s that it matches?
4. Does the last shift, the one that moves the last letter to the front, need its own case?

## Traps

- **Skipping the length check.** Ask: "Can goal be longer than s and still be a shift?" Let them run `longer-goal-trap`.
- **Missing the last shift.** Ask: "Which shift moves the last letter to the front?" Let them run `last-shift`.

## Prerequisites

- Substrings and how to search for one.
- String slicing and joining.
