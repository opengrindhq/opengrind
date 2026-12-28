## Pattern

Turn every spelling into one exact, simplest form, then compare the forms. Here the form is a fraction divided by its greatest common divisor.

## Key insight

Shift a repeating number by the length of its block, and the endless digits after the dot stay the same. Subtract one copy and they cancel. So a block of two digits is worth itself over 99, and one of three digits is itself over 999.

## Questions that lead there

1. Show `question`. What do the brackets mean, and what number is each string?
2. How would you check two such strings with no cleverness? Show `digit-by-digit`, then step through it. How big is the gap between 5.(9) and 6?
3. What form of a number has no endless digits?
4. Take 0.(36). What do a hundred copies look like after the dot? Show `cancel` up to the hundred copies.
5. What happens if you take one copy away? Show the last stage. So what is one copy worth?
6. What changes when the block has one digit, or four?
7. In 0.1(36) a digit stands before the block. How do you move it out of the way, and what does that do to the bottom?
8. Show `worksheet`, and step to the first top and bottom. Where do 135 and 990 come from?
9. The second string gives 1350 over 9900. Are the two numbers equal? How can you tell for certain? Step to the end.
10. What does the same rule make of 5.(9)? Show `nines-gone`, then step through it.

## Traps

- **Comparing written-out digits.** Ask what gap is left between nines that never end and the next integer. Let them run `nines-tail-equal`.
- **Not dividing by the common divisor.** Ask what 3 over 9 and 33 over 99 have in common. Let them run `third-spelled-twice`.
- **Using a power of ten for the block.** Ask whether 0.(3) is 3 tenths, and which part that forgets. Let them run `third-spelled-twice`.
- **Forgetting the digits before the block in the bottom.** Ask how many copies they have after moving the dot. Let them run `nines-inside`.
- **Using 32-bit integers.** Ask how large the top can get with twelve nines. Let them run `full-width-equal`.

## Prerequisites

- Place value: moving the dot one place multiplies by ten.
- Simplifying a fraction with the greatest common divisor.
- Splitting a string at a character.
