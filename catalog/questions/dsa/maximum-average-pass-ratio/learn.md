## Pattern

Greedy with a max-heap: give each student to the class that gains the most right now, and let the heap keep that class in front.

## Key insight

What matters is how much a ratio rises, not how high or low it is. A student changes only the class they join, and a class's gain never grows. So the largest gain now is always safe to take, and only one class goes back into the heap.

## Questions that lead there

1. Show `question`. If one student joins class 1, what happens to its ratio? What happens to the other three?
2. The average is the ratios added up and divided by the number of classes. So what should each student make as large as possible?
3. Which class would you help first, and why? Let them guess before you show anything.
4. Show `scan`, then take the first step. Class 0 has the lowest ratio. Why does it get less out of one student than class 1?
5. Step through the rest. How many classes are checked for each student? What is that for 100,000 classes and 100,000 students?
6. After a student joins a class, which gains can change?
7. So what do we need to find fast, again and again? Show `heap-walk` at its start.
8. Step through it. Class 1 comes to the front twice. Is its gain the same the second time?
9. Can a class we passed over ever have a larger gain later? What does that say about taking the largest now?
10. Show `lowest-first`, then step through it. Where did most of the students go, and what did they add?

## Traps

- **Helping the lowest ratio.** Ask what one student does to a class of a hundred. Let them run `lowest-ratio-trap`.
- **Choosing the highest ratio after adding.** Ask how much a class at 9 of 10 can still rise. Let them run `lift-the-low-class`.
- **Keeping the old gain.** The class just helped has a smaller gain now. Ask what happens if the heap never hears about it. Let them run `example-4`.
- **Adding only to the pass count.** The student also joins the total. Let them run `example-1`.

## Prerequisites

- Fractions, and what happens when the top and the bottom both grow by one.
- Heaps: taking the largest item out and putting one in.
- Greedy choices, and why one needs a reason.
