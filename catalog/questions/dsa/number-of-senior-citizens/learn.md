## Pattern

Reading one field from a fixed-width record, then counting the records that pass a test on it.

## Key insight

Every code has the same layout, so the age is always at positions 11 and 12. One slice and one comparison settle each passenger.

## Questions that lead there

1. Show `question`. Which columns hold the age?
2. Does a different phone number or gender letter ever move the age? Why not?
3. Look at the codes one under another. What do you notice about where the ages sit?
4. How do you turn the two characters `0` and `5` into the number 5?
5. The question says "strictly older than 60". What happens to a passenger who is exactly 60?
6. Now put it together: what do you do with each code? Show `read-ages`, then step through it.
7. Could you save work by reading only the first digit of the age? Which ages would go wrong? Show `tens-only`, then step through it.
8. How many codes do you read, and how much work is each one?

## Traps

- **Counting exactly 60.** Ask whether "strictly older" includes 60 itself. Let them run `exact-sixty`.
- **Only the first digit.** Ask what the first digit of 61 is, and what the first digit of 60 is. Let them run `just-sixty-one`.
- **Starting one place too early.** A slice that starts at position 10 takes the gender letter with it. Ask which character sits at position 10. Let them run `one-senior`.

## Prerequisites

- Taking a run of characters out of a string by position.
- Turning digit characters into a number.
