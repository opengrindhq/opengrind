## Pattern

Compare two numbers by what they contain, not by how they are written, and check a short list of candidates.

## Key insight

Reordering never changes how many times each digit appears. So n can be reordered into a power of two exactly when some power has the same digit counts. Few powers are short enough to match, so check them all.

## Questions that lead there

1. Show `question`. How would you answer this for 812 with no cleverness at all?
2. How can you tell that a number is a power of two? Show `orders`, then step through it: what does the last order have that the others don't?
3. What should happen to an order that starts with zero? Show `leading-zero`, then step through it.
4. How many orders can nine digits have? How many powers of two have ten digits or fewer?
5. So which of the two lists would you rather walk through?
6. When you reorder a number, what stays the same? Show the start of `compare-powers`: what do the ten boxes of the top row say?
7. Two numbers fill the ten boxes the same way. What does that tell you?
8. Now step through `compare-powers`. Why is one red box enough to rule a power out?
9. Which power is the last one worth checking? Can it be bigger than n?

## Traps

- **Letting an order start with zero.** Ask what 20 reads as when its zero goes first. Let them run `twenty`.
- **Stopping at powers no bigger than n.** Ask whether an order can be bigger than the number it came from. Let them run `forty-six`.
- **Comparing only a total, such as the sum of the digits.** Ask whether 1234 and 64 have the same digits: both add up to 10. Let them run `example-2`.

## Prerequisites

- Counting into a list of ten boxes, one for each digit.
- Taking the last digit off a number with a remainder and a division.
- Powers of two, and what they look like in binary.
