## Pattern

Choose by value first, then scan once for the positions. Removing copies before sorting makes each value count once.

## Key insight

Equal elements are all kept or all left out. So pick the k largest different values once, then keep every position that holds one of them.

## Questions that lead there

1. Show `question`. What does k count here, positions or values?
2. Take one position, say the one holding 3. How could you tell whether 3 is one of the two largest values?
3. What if the array holds two copies of 5? How many values larger than 3 is that? Show `count-larger`, then step through it.
4. How much work is that for 10,000 elements? Where is the same answer worked out twice?
5. Two positions hold the same value. Can one be in the answer and the other out?
6. So what should you choose first? Suppose you sort the whole array and take the first k elements. What happens? Show `copies`, then step through it.
7. What has to go before you sort? Show `choose`, then step through it.
8. In that order, what does a value's place tell you about it?
9. You have the values, but the answer is positions. How do you get them back, in increasing order? Show `scan`, then step through it.
10. What does each part cost, and which part costs the most?

## Traps

- **Letting copies use up k.** Ask: "How many different values did you pick?" Let them run `top-value-repeats`.
- **Returning k positions.** Stopping after k positions loses the other copies. Let them run `equal-pair`, where k is 1 and the answer has two positions.
- **Returning positions in value order.** Collecting the positions of the largest value first, then the next, mixes the order. Let them run `k-takes-every-value`.
- **Returning the values.** Ask what the answer to the first example lists: values, or where they are.

## Prerequisites

- Sorting a list from largest to smallest.
- A set, and why looking a value up in it takes about constant time.
- Reading an array with both the position and the value at hand.
