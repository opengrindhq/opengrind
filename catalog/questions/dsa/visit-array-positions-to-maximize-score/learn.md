## Pattern

Dynamic programming over two states: the best score of a walk that ends on an even value, and the best that ends on an odd one.

## Key insight

The fee depends only on whether the earlier value was even or odd. Among the earlier even positions, all cost the same, so only the one with the highest score matters. The same holds for the odd ones. Two scores stand in for every earlier position.

## Questions that lead there

1. Show `question`. All values are positive. Why not land on every one?
2. Show `take-all`, then step through it. What did landing on the 2 really cost?
3. What if you jump only when the next value is worth more than its fee? From the 6, is going to the 3 a good idea?
4. If you knew the best score of a walk ending at each earlier position, how would you find the best one ending here? Show `every-way-in`, then step through it.
5. Why is the answer the highest box, and not the last?
6. How many looks back is that for 100,000 values?
7. Two earlier positions are both even. One has 6 and the other has 10. Can the 6 ever be the better place to come from?
8. So how many earlier scores do you need? Show `lanes`, then step through it.
9. At the 2, why does crossing beat staying, even with the fee?
10. No walk has reached an odd value yet. What should its best score be?

## Traps

- **Landing on every position.** A small value can cause two changes. Let them run `skip-two-switches`.
- **Refusing any jump that loses points.** A losing jump can open a run of good values. Let them run `example-4`, where that rule gives 15 and not 18.
- **Starting an unreached best at 0.** The walk then starts without its first value. Let them run `pair-costly-switch`, where that gives 4 and not 3.
- **Returning the last score.** The walk may stop earlier. Let them run `example-3`.
- **A 32-bit total.** In C++ or Java it overflows. Let them run `large-alternating`, where the answer is 50 billion.

## Prerequisites

- One pass over a list with a running best.
- Telling even from odd with the remainder after dividing by 2.
