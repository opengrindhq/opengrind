## Pattern

One pass from the left that fixes the first place a swap can help, then one swap and stop.

## Key insight

Read the digits from the left. Until a digit has a bigger digit after it, nothing can improve, and the digits so far never grow to the right. The first digit that has a bigger one later is the one to change. Bring the biggest later digit forward, and take the last copy of it, because the digit that moves out lands where it hurts least.

## Questions that lead there

1. How many swaps are there for a nine-digit number? Could you just try them all?
2. Which digit do you want at the front? Where can it come from?
3. Is there a position where swapping can never help? What do the digits there have in common?
4. What is the first position where a swap helps?
5. Two digits are equal. Which copy should move, and why?
6. Where do you need to look to find the bigger digit: the whole number, or only what comes after?

## Traps

- **Taking the first copy of the bigger digit.** Ask: "Two 9s are the same digit. Which one leaves the smaller digit in the best spot?" Let them run `first-occurrence-trap`.
- **Searching the whole number for the biggest digit.** Ask: "What if the biggest digit is already at the front?" Let them run `global-max-trap`.
- **Forcing a swap.** Ask: "What should happen when no swap makes the number bigger?" Let them run `decreasing-digits`.

## Prerequisites

- Digits and positions in a number, and comparing digits.
- A single pass over a list, with a small table of last positions.
