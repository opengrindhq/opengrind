## Pattern

A queue with a count for each value. Drop items from the front once they can never be the answer again.

## Key insight

No value leaves the line, so a count never goes down. A repeated number at the front can be dropped for good. When the front has count 1, it is the answer.

## Questions that lead there

1. Show `question`. After the line starts, which number is the first unique one, and why isn't it the front?
2. How would you answer a show with no cleverness at all? Show `recount`, then step through it.
3. How many numbers did each show count? What would that cost with a hundred thousand in line?
4. Which of those counts could you have kept, and what must an add do to keep them right?
5. Once a number has appeared twice, can it ever be unique again? Why not?
6. So what can you do with a repeated number at the front? Show `drop-front`, then step through it.
7. When does a show stop dropping, and why is it safe not to look behind the front?
8. What should a show return when the line runs empty?
9. One show can drop many numbers. How many times can each number be dropped over the whole run?

## Traps

- **Looking only at the front.** A repeated front hides the unique number behind it. Let them run `trap-skip-repeated-front`.
- **Returning the newest unique number.** The answer is the one nearest the front. Let them run `trap-oldest-unique`.
- **Ignoring a repeated add.** A value added again is a repeat, so its count must rise. Let them run `trap-add-repeats-value`.
- **Reading an empty queue.** Every number may have been dropped. Ask what the front is then. Let them run `all-equal-queue`.

## Prerequisites

- A queue: add at the back, remove from the front.
- A hash map from a value to its count.
