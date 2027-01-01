## Pattern

Sort by one list, then sweep it while a heap keeps the k largest values of the other list.

## Key insight

Take the positions from the smallest nums1 value up. Every smaller position has then gone by before it is needed. A heap holds the k largest nums2 values that went by, and their running total is the next answer.

## Questions that lead there

1. Show `question`. What does nums1 decide for a position, and what does nums2 decide?
2. Take position 0. Which positions are smaller, and what is its answer?
3. How would you answer every position with no cleverness? Show `each-position`, then step through it.
4. What is read and sorted again at every step, and what does that cost for 100,000 positions?
5. If a value is smaller than 5, is it smaller than 7 too? So which positions stay allowed when the limit rises?
6. In what order would you take the positions? Show `rising-limit`, then step through it.
7. When you hold one value too many, which one leaves, and why is it never needed again?
8. Two positions tie in nums1. When may their values join?

## Traps

- **Answering ties one at a time.** Ask: "Is 1 smaller than 1?" Let them run `ties-pair`.
- **Adding a position's own value before it reads the total.** Ask what the only position can choose from in `single-index`.
- **Never dropping the smallest value.** Ask: "How many values are in your total now?" Let them run `k-one-chain`.
- **Returning the answers in sorted order.** Ask which position each total belongs to. Let them run `decreasing-run`.

## Prerequisites

- Sorting a list of positions by a key.
- Heaps, in particular keeping the k largest values.
- A running total that changes as values join and leave.
