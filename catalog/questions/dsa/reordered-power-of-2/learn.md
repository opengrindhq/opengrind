## Pattern

Compare two numbers by what they contain, not by how they are written, and check a short list of candidates.

## Key insight

Two numbers are rearrangements of each other exactly when they use the same digits the same number of times. The question then becomes whether some power of two has the same digit counts as n. There are only about forty powers of two in range, so the check is short.

## Questions that lead there

1. If the order of the digits doesn't matter, what could you compare instead?
2. How many arrangements does a 9-digit number have, and how many powers of two are there?
3. Two numbers with the same digits: what do they have in common?
4. Can a power of two start with a zero?
5. Could a rearrangement be bigger than n? Which powers do you need to check?

## Traps

- **Letting an arrangement start with zero.** Ask what 20 reads as when its digits are reordered. Let them run `twenty`.
- **Stopping at powers below n.** Ask whether a rearrangement can be bigger than the number it came from. Let them run `forty-six`.

## Prerequisites

- Counting with a map or a fixed table of ten digits.
- Powers of two, and how many fit under a billion.
- Why a power of two has exactly one bit set.
