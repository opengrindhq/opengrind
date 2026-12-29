## Pattern

One greedy pass from left to right that counts the braces with no partner. A short sum then turns the two counts into flips.

## Key insight

After pairing all that can pair, the leftovers are some closers, then some openers. One flip makes a pair out of two of the same kind. So each count costs half, rounded up, and the two halves are rounded separately.

## Questions that lead there

1. Show `question`. When could no number of flips ever work? Think about the length.
2. How would you find the least cost with no cleverness at all? How many sets of flips is that for 20 braces?
3. Which braces need no flip? What does a closer need to find before it?
4. What if nothing is waiting? Show `scan`, then step through it.
5. The pass leaves some closers and some openers. Can a left-over opener ever stand before a left-over closer?
6. Show `flips` with only the leftovers. Take two closers next to each other. How many flips do they need?
7. Show two of a kind. One closer and one opener are left. Is one flip enough for them?
8. Show the odd ones. So what does each count cost?
9. Could a cleverer choice use fewer? Show `fewest`. How many extra closers are in the front part, and how far does one flip lower that?
10. Show the back part. Why do the two costs add?

## Traps

- **Rounding the halves down.** Ask: "One closer is left over. Are zero flips enough?" Let them run `one-each-trap`.
- **Adding the two counts, then halving.** Ask: "Can the odd closer and the odd opener share one flip?" Let them run `closers-then-openers`.
- **Letting the count of waiting openers go below zero.** Ask what a count of minus one does to the next pair. Let them run `alternating-wrong`.
- **Forgetting the odd length.** Ask what a string of one brace can become. Let them run `lone-closer`.

## Prerequisites

- Strings and a single pass over them.
- What makes a string of braces valid.
