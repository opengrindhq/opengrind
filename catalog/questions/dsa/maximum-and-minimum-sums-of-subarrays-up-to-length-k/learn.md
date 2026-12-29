## Pattern

Adding up a value over every part where it is the largest or the smallest. A monotonic stack finds how far each value reaches, and inclusion-exclusion counts the parts that fit the length limit.

## Key insight

A value stays the largest until its part grows into a bigger one, on either side. So it has a fixed number of starts and of ends. The parts that fit in `k` make a triangle of steps left and right. Take off the steps too far left and the steps too far right, and add back what was taken off twice. One product then adds all of that value's parts.

## Questions that lead there

1. Show `question`. Which parts count here, and what does the part [1, 5] add?
2. How would you add them all up with no cleverness? Show `every-part`, then step through it.
3. How many parts is that for 80,000 values when `k` is as large?
4. Look at the finished grid of largest values. How many cells does the first 6 fill, and what do they add together?
5. For one value, what stops its part from growing further left while it stays the largest?
6. A bigger value arrives. Can an earlier, smaller one still stop anything later? Show `count-starts`, then step through it.
7. If two equal values are the largest in one part, which one should own it? What must change on the right side? Show `count-ends`, then step through it.
8. With no length limit, how many parts would a value own? What does `k` change?
9. Take every way to step left and right that fits in `k`. Which of them can this value not use? Show `count-pairs`, then step through it.
10. Why is one part added back when a value is the largest only on its own?
11. Show `whole-blocks`, then step through it. How do you know no cell is missed or filled twice?

## Traps

- **Forgetting the length limit.** Starts times ends counts the long parts too. Let them run `cap-matters`.
- **Limiting each side on its own.** Taking at most k starts and at most k ends still lets a long start meet a long end. Ask how long the longest such part is. Let them run `scattered`.
- **Not adding back.** A part that goes too far both ways was taken off twice. Let them run `climbing`.
- **Counting ties twice.** Neither side stops at an equal value, so both claim the part. Let them run `threes`.
- **Dropping ties.** Both sides stop at an equal value, so nobody owns that part. Let them run `threes` again.
- **A 32-bit total.** Ask how large the sum can get with every value at the top. Let them run `big-equal`.

## Prerequisites

- A stack, and why each item is pushed and popped at most once.
- The sum 1 + 2 + … + n, which counts the cells of a triangle.
- When a sum needs 64 bits.
