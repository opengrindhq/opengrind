## Pattern

Go through the items in a fixed order and take each one. When the plan stops fitting, give up the item that frees the most room. A max-heap finds it.

## Key insight

Taking courses in order of last day loses nothing. When a course makes the plan late, one has to go. The longest one frees the most days, and every course after it only starts earlier.

## Questions that lead there

1. Show `question`. Could she take all five courses? How do you know?
2. Two courses are both in the plan. One is due sooner. Which should go first, and why does that never hurt?
3. With that order fixed, what do you need to remember about the courses taken so far?
4. Show `every-total`, then step through it. Why do the green cells stop at the course's last day?
5. How many cells is that for 10,000 courses and 10,000 days?
6. Try keeping only one plan: take each course that still fits. Show `never-give-up`, then step through it. Which course caused the trouble?
7. You find out too late that a course was a bad choice. What could you do about it?
8. One course has to go. Each counts as one, so which would you give up?
9. What happens to the courses after it? Can any of them become late?
10. Show `give-up-longest`, then step through it. How do you find the longest course quickly each time?

## Traps

- **Taking the shortest courses first.** Ask which of two courses is due sooner, and what happens if it waits. Let them run `short-first-trap`.
- **Never giving up a course.** Ask what a long course taken early costs the ones after it. Let them run `deadline-order-trap`.
- **Rejecting a course that ends exactly on its last day.** Ask whether finishing on the last day counts. Let them run `single-fits`.

## Prerequisites

- Sorting a list of pairs by one field.
- Heaps: adding a value and taking out the largest.
- Saying why a greedy choice is safe, at least informally.
