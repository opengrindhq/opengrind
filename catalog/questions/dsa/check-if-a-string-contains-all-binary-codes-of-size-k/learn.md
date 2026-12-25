## Pattern

A window of fixed size slides along the string. Each window is kept as a number, and an array remembers which numbers have come up.

## Key insight

A code can only appear as one of the string's windows of length k. So read the windows once and count the different ones, instead of searching for each code. Neighbouring windows share all but one character at each end, so the next window's number comes from the last one in constant time.

## Questions that lead there

1. Show `question`. Where does each of the four codes appear? May two of them overlap?
2. How would you check with no cleverness at all? Show `search-each`, then step through it.
3. How many codes are there when k is 20? What does each search read again?
4. Turn it around. Where in the string could a code be? How many places is that?
5. Show `collect`, then step through it. There are more blocks than codes, so why is the answer false?
6. When the block moves one place, which characters stay, which one leaves and which one joins?
7. Read a block as a binary number. How do you get the next number from the last one? Show `slide`, then step through it.
8. What does the mask clear, and when does it have nothing to clear?
9. Each code is now a number from 0 up. How would you remember which ones have come up? Show `mark-off`, then step through it.
10. Why does it stop before the end of the string?

## Traps

- **Counting windows instead of different codes.** Ask: "If the string is long enough, does every code have to appear?" Let them run `pigeonhole-trap`.
- **Dropping the last window.** Ask: "Which window does your loop reach last?" Let them run `last-window-needed`.
- **Never clearing the old bit.** Ask: "After three characters, how many bits does your number hold?" Let them run `example-4`.
- **Building the codes without zeros in front.** Ask: "What does your code for the number 0 look like when k is 2?" Let them run `missing-pair`.
- **Counting before the first full window.** Ask: "You have read one character and k is 2. Which code is that?" Work through the string 01110 with k equal to 2 by hand: 00 is missing.

## Prerequisites

- Substrings, and sliding a window of fixed size along a string.
- Binary numbers, bit shifts and masks.
- A set, and an array used as a list of flags.
