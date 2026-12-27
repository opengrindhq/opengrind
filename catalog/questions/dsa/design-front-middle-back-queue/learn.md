## Pattern

Two deques that meet at the middle, with their sizes kept equal or one apart.

## Key insight

An end is cheap to change and a middle is not. Cut the queue at its middle, and the middle becomes the last item of the front half. Each call changes the sizes by one, so moving one item across the cut always repairs them.

## Questions that lead there

1. Show `question`. After the first three pushes, what does the queue look like from front to back?
2. With everything in one list, at which place does a middle push go? At which place is a middle pop?
3. Why are those two sums different when the count is even?
4. Show `one-list`, then step to `push_front(9)` and to `push_middle(3)`. Which items move, and why?
5. Which end of the list never makes anything move? What would make the middle cheap in the same way?
6. If the queue is cut in two, how many items should each half hold, so that the middle is always the last of the front half?
7. Show `two-halves` and step through it. Before each step, ask which half changes and whether an item must cross.
8. Why is one item always enough to put the sizes right?
9. The front item leaves. Does the middle change? Show `left-uneven`, then step through it.

## Traps

- **Taking the wrong middle when the count is even.** Popping at place `count // 2` takes the one nearer the back. Let them run `even-middle-pop`.
- **Not repairing the sizes after a pop at an end.** The count changed, so the middle moved. Let them run `front-pop-then-middle`.
- **Adding a middle push to the end of the front half when it already has the extra item.** The new item lands after the old middle, not before it. Let them run `push-middle-odd`.
- **Popping the back only from the back half.** With one item, the back half is empty and the front half holds it. Let them run `example-3`.

## Prerequisites

- Queues, and lists that add and remove at both ends.
- What inserting into the middle of a list costs.
