## Pattern

Count the decodings of each beginning of the string by their last piece, and multiply by how many choices that piece has.

## Key insight

The last piece is the last character alone, or the last two together. A star only changes how many letters or codes that piece can be. So multiply the count one character back by the letters, and the count two back by the codes, and add. Only the two newest counts are ever read.

## Questions that lead there

1. Show `question`. What do you choose to make one decoding?
2. How would you list every decoding of this string? Show `every-walk`, then step through it.
3. Look at the blue row. What changes from box to box, and what is walked again each time?
4. If that work is the same nine times, what could you do instead of walking it nine times?
5. How many letters can a star be alone? A 7? A 0?
6. Now take two neighbours as one piece. How many codes can `2*` make? Show `pair-codes`, then step through it, asking for the count before each step.
7. How many would `1*` make, and why is it more than `2*`?
8. What is the last piece of any decoding? What is left when you take it away?
9. Why do you multiply inside each kind of last piece, and add across the two kinds?
10. Show `two-counts`, then step through it. Which boxes does a step read, and which are never read again?

## Traps

- **Counting only one code for a star before a digit.** Ask: "Which codes end in 5?" Let them run `star-five`.
- **Letting a star after a 1 be a 0.** Ask: "The star is in second place. Can it make 10?" Let them run `eleven-star`.
- **Counting 27, 28 and 29.** Ask: "Which of 21 to 29 are letters?" Let them run `two-star-three`.
- **Always giving a star before a digit two codes.** Ask: "Is 28 a letter?" Let them run `star-then-eight`.
- **A zero standing alone.** Ask: "Which letter is 0?" Let them run `lone-zero`.

## Prerequisites

- Reading a string one character at a time.
- Counting: multiply independent choices, add cases that don't overlap.
- Taking a remainder at each step, so a count stays small.
