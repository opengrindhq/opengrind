## Pattern

Repeatedly give one unit to whichever choice gains the most right now, and keep that choice ready in a heap so each step is quick.

## Key insight

Adding a student only changes the class that receives it. So the gains of all the other classes stay the same, and a heap of gains needs only one update per student. The gain that matters is the rise in the ratio, not the ratio itself.

## Questions that lead there

1. If you add one student to each class in turn, which numbers change?
2. Two classes have the same ratio but very different sizes. Does one student move them equally?
3. What does a class's gain depend on: its ratio, or how far the student moves it?
4. After you give a student to a class, which gains change, and which stay the same?
5. How can you find the largest gain without scanning every class each time?

## Traps

- **Highest ratio after adding wins.** Ask whether a class already near 1 gains much. Let them run `lift-the-low-class`.
- **Lowest ratio gets the student.** Ask what one student does to a very large class. Let them run `lowest-ratio-trap`.
- **Large totals with a big gap.** Ask whether the ratio after adding tells you the gain. Let them run `large-totals-gap`.

## Prerequisites

- Fractions and how a ratio changes when its top and bottom both rise by one.
- Heaps: push, pop, and reading the largest item.
- Greedy choices, and why a choice that is best now can still be checked one step at a time.
