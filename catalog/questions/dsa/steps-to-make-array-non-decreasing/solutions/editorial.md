## Simulate every step

An element can be safe in one step and gone in a later one. What stands right before it keeps changing.

The simplest way is to play the steps out. In each step, build a new array that keeps every element not smaller than the one right before it. Stop when nothing goes, and count the steps.

The picture below does this on the first example. Each row is the array as one step begins. Follow the 6 at the end. It outlasts one element after another, until the 8 is right before it.

<figure data-figure="every-step"></figure>

This is correct, because it does what the statement says. But a step reads the whole array and may remove only one element. Take two huge values, then 1, 2, 3 and so on up to 99,998. Each step removes only the first of the small ones. That is 99,998 steps and about 5 billion comparisons, which is too slow.

One step is O(n), and there can be almost n steps, so the time is O(n²) in the worst case. The new array takes O(n) space.

## Left to right with a stack

Don't replay the steps. Read from left to right, and ask of each new element: in which step does it go?

Take the nearest bigger element on its left. Everything between the two is not bigger, so nothing there can remove the new element. But while any of it stands, the bigger element can't reach the new one. **So an element goes one step after the slowest element in between.** If nothing is in between, it goes in step 1. If nothing on its left is bigger, it never goes.

The picture below shows this. Watch the row where each cross lands. The orange cell is the bigger element, and every cell between the two is white, because those elements have gone.

<figure data-figure="waiting"></figure>

Now we need the slowest element in between, without looking at all of them. Keep earlier elements on a stack. For each new element, take off (pop) every element on top that is not bigger, and remember the largest step among them. If something is left on the stack, it is bigger, so the new element goes one step after that. Then put the new element on top.

What stays on the stack always goes down from bottom to top, so this is called a monotonic stack.

<figure data-figure="stack-walk"></figure>

The answer is the largest step of all.

### Why nothing is missed

Some elements in between were taken off earlier, so the new element never sees them. That is safe. The element that took them off also outlasted them, so its own step is later than theirs.

The nearest bigger element may itself go first. Whatever removed it is bigger still and takes its place, so the new element still goes in the same step.

### Two slips

**Leaving equal elements on the stack.** An equal element removes nothing. On `[3, 5, 5]` this returns 1, but the answer is 0.

<figure data-figure="equal-stays"></figure>

**Waiting for the last one off, not the slowest.** On `[4, 5, 3, 1, 1, 3]` this returns 2, but the answer is 3.

<figure data-figure="last-one-off"></figure>

### Cost

One element may take many off the stack. But each goes on once and comes off at most once, so the whole pass is O(n) time. The stack and the list of steps take O(n) space.
