## Pattern

Choosing which bits to change: build a mask whose ones mark those bits, then toggle them all with one XOR.

## Key insight

XOR with 1 toggles a bit, and XOR with 0 keeps it. So a mask with ones in the rightmost k positions, and zeros everywhere else, toggles exactly those bits. That mask is a single 1 shifted left by k, minus one.

## Questions that lead there

1. Show `question`. What goes in each box of the result, and what number do the bits make?
2. How would you do it one bit at a time? What do you add or subtract at each position?
3. How many passes is that, and what must each pass check?
4. Take one bit and put a 1 next to it. Which operation gives the opposite of the first bit, whichever it was?
5. What does the same operation give when you put a 0 next to it?
6. So which number would you put under 10 to toggle its rightmost three bits and keep the rest?
7. What is 8 in binary, and what is one less than 8? Show `toggle-all`, then step through it.
8. In the last step, why do the grey bits stay as they were?
9. Now try n = 5 and k = 8. How many bits must toggle? Then show `left-out` and step through it.

## Traps

- **Stopping at the top bit of n.** Ask what the zeros above it become when k reaches them. Let them run `clamp-trap`, where 5 must become 250.
- **Forgetting to take one away.** A single 1 shifted left by k toggles one bit, just left of the ones wanted. Let them run `example-1`, where it gives 2.
- **Leaving out the brackets.** `1 << k - 1` subtracts first, so it is a single 1 again. Let them run `example-1`, where it gives 14.
- **Using OR in place of XOR.** OR turns each 0 into 1 but leaves each 1 alone. Let them run `example-2`, where 7 must become 0 and OR gives 7.

## Prerequisites

- Binary numbers, and what each bit is worth.
- Shifting a number left, and what it does to a single 1.
