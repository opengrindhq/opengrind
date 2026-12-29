## Pattern

Compare two plans, one that keeps the order and one that pays for the best order. The best order comes from sorting, backed by an exchange argument.

## Key insight

One payment of k can put arr in any order, so it is paid once or not at all. Once it is paid, two changes that cross can trade targets and the gaps never grow. So the smallest element gets the smallest target, and so on up.

## Questions that lead there

1. Show `question`. What does each kind of move cost, and what can it do?
2. If you cut arr into single elements, which orders can one rearrangement reach?
3. So would you ever pay for a second one?
4. What does an order cost in all? Show `every`, then step through it. Which order needs no payment?
5. All the other orders cost the same payment. So how many plans are there to compare?
6. What does keeping the order cost? Show `in-place`, then step through it. What do you notice about the lines?
7. Show `trade` at its first stage. One element starts lower and ends higher. What must happen on the way?
8. If they trade targets there, what happens to the cost? Show the second stage.
9. Can going straight to the new target cost more? Show the last stage.
10. So when no changes cross, who gets the smallest target? Show `pay-once`, then step through it.
11. We never rearrange brr. Why is it fine to sort a copy of it?

## Traps

- **Always paying for a rearrangement.** Ask: "What should it cost when the lists already match?" Let them run `already-equal-trap`.
- **Paying but pairing in the given order.** Ask: "What did the payment buy you, if nothing moved?" Let them run `example-1`.
- **Taking the nearest free target.** Ask: "What does that leave for the elements that come later?" Let them run `example-4`.
- **Sorting only one list.** Ask: "If just arr is in order, which target is each element standing on?" Let them run `mixed-gaps`.
- **A 32-bit total.** Ask: "How big can k be before you add a single gap?" Let them run `edge-values`.

## Prerequisites

- Sorting a list of numbers.
- The distance between two numbers as an absolute difference.
