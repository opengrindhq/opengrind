## Pattern

A window of fixed length slides over the string, and a hash set remembers every window already passed.

## Key insight

One lookup answers "has this piece come before?", so no window needs comparing with another. Ten letters of four kinds fit in twenty bits. So a window is one number, and the next window's number comes from it in one step.

## Questions that lead there

1. Show `question`. Where can a ten-letter piece start? Can two of them overlap?
2. How would you find the repeats with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 100,000 letters?
4. You are reading the string from left to right. What would you have to remember to know that a piece has come before?
5. There are only four letters. How many bits does one letter need? How many do ten letters need?
6. Slide the window by one letter. Which letters stay, which one leaves and which one joins? Show `slide`, then step through it.
7. So how do you get the next number from the last one?
8. Show `codes-seen`, then step through it. What does it mean when the table already has a number?
9. At the last step the number is found again. Why is nothing added?

## Traps

- **Listing a piece every time it comes back.** Ask: "If a piece appears four times, how often should it be in the answer?" Let them run `many-repeats`.
- **Cutting the string into blocks of ten.** Ask: "Which block holds the piece that starts at position 1?" Let them run `overlap-trap`.
- **Never dropping the oldest letter.** Ask: "After fifteen letters, how many letters does your number hold?" Let them run `example-1`.
- **Looking up before ten letters are read.** Ask: "What is the number for one A? And for two?" Let them run `overlap-trap`.

## Prerequisites

- Substrings, and sliding a window of fixed length over a string.
- Bit shifts and masks.
- A hash set.
