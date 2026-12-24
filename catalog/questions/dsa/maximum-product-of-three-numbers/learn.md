## Pattern

Running extremes: when only the largest and smallest values can matter, keep those few in slots and read the list once.

## Key insight

Two negatives multiply to a positive. So the best product is either the three largest values, or the two smallest with the largest. Only five values can ever matter.

## Questions that lead there

1. Show `question`. Which three values would you try first, and why?
2. How would you be sure, with no cleverness at all? Show `every-triple`, then step through it.
3. Which products came out below zero? What did the signs have to do with it?
4. About how many choices is that for 10,000 values?
5. How many negatives can a product above zero have?
6. With no negatives, which three values are best? With two negatives, which two, and which third value?
7. Where are all of those once the list is in order? Show `two-ends`, then step through it.
8. What if every value is negative? Show `all-below-zero`. Which three are closest to zero?
9. How many values did we read from the ordered list? Do we need the whole order to find them?
10. Show `hold-five`, then step through it. What does the grey band mean, and can it ever shrink?

## Traps

- **Taking only the three largest.** Ask what two values far below zero multiply to. Let them run `negatives-trap`.
- **Taking the three biggest sizes.** Ask what sign the product has. Let them run `one-big-negative`.
- **Taking only the two smallest with the largest.** Ask what happens when every value is positive. Let them run `all-positive-trap`.
- **Starting the best product at 0.** Ask what the answer is when every value is negative. Let them run `example-3`.
- **Losing a value when a new largest arrives.** The old first and second both move down. Ask where the old first goes. Let them run `unsorted-typical` and `sorted-large`.

## Prerequisites

- Sorting a list and reading its two ends.
- The sign of a product of negatives.
