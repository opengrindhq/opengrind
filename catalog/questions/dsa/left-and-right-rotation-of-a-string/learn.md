## Pattern

A rotation is one cut and one swap: cut the text into two pieces and join them the other way round.

## Key insight

After `n` moves every letter has moved once and the text is back. So only the moves left over after the full turns count: `k = d % n`. A left rotation by `k` moves the first `k` letters behind the rest, all at once. A right rotation brings the last `k` letters to the front. So it is the same swap with the cut at `n - k`.

## Questions that lead there

1. Show `question`. What does one left move do to the text? Do two by hand.
2. What would it cost to make all `d` moves, if the text and `d` are both 100,000?
3. Show `full-turn` and step to the fourth move. What has happened to the text, and why?
4. Finish `full-turn`. So how many of the `d` moves really count?
5. Look back at the row for move 3. Which letters are at the end, and in what order? Could you put them there in one go?
6. Show `two-cuts` and step to the left rotation. Where is the cut?
7. For the right rotation, which letters must come first? How many letters stand before them? Then finish `two-cuts`.
8. What do the two pieces look like when no moves are left over?
9. What if you cut at d without taking the full turns off? Guess first, then step through `cut-past-end`.
10. What if both rotations use the cut at `k`? Guess first, then step through `same-cut-twice`.

## Traps

- **Cutting at d itself.** Ask: "The text has 6 letters and d is 100,000. What is in each piece?" Let them run `wide-gap-trap`.
- **The same cut for both rotations.** Ask: "Which letter comes first after a right rotation by 2 of abcdef?" Let them run `right-direction-trap`.
- **Testing the right rotation only where both rotations are equal.** Ask: "Can a test pass even with the wrong cut?" `two-letters` does: half of its length is left over.

## Prerequisites

- Taking a piece of a string by position, and joining two strings.
- The remainder of a division.
