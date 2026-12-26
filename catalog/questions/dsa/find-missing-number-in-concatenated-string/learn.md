## Pattern

Read a digit string as a run of numbers, where each piece allows only two next numbers, and count the ways the rest can finish.

## Key insight

Where a piece ends and how long it is give its value. The next piece must be one more, a plain step, or two more, a skip. So the rest of the split depends only on the end, the length, and whether the skip was used.

## Questions that lead there

1. Show `question`. How would you split `8911` by hand?
2. How would you try everything? Show `every-split`, then step through it. How many splits do `n` digits have?
3. Look at the rows that failed at the first step. What did the next piece have to be?
4. You have placed 9. Do you need to know what came before it to go on? What do you need to know?
5. The string ends right after a piece. When does that split count?
6. Show `fill-table`, then step through it. Before each step, ask which two numbers may come next, and whether the digits left start with one of them.
7. At piece 9, why is the count 1 with the skip unused and 0 with it used?
8. At piece 8, which row do you copy, and why don't you look at 11 again?
9. Which first pieces can a split have? Show `first-piece`, then step through it.
10. Would `103` be 1 and 3? Show `leading-zero`, then step through it. What about `14`? Show `big-jump`, then step through it.
11. How many pieces can end at one position? So how much work is there for each digit?

## Traps

- **Taking only one-digit first pieces.** Ask: "What if the string starts with a two-digit number?" Let them run `two-digit-start`.
- **Allowing a zero in front.** Ask: "Would anyone write the number three as 03?" Let them run `leading-zero-trap`.
- **Taking any larger number as a skip.** Ask: "How many integers are missing between 1 and 4?" Let them run `two-missing-trap`.
- **Forgetting that a skip is required.** Ask: "Which integer is left out of 1, 2, 3?" Let them run `example-3` and `single-digit`.
- **Refusing the number 0.** Ask: "Is 0 on its own a piece?" Let them run `zero-start`.

## Prerequisites

- Reading part of a string as a number.
- Working out small answers first and building larger ones from them.
