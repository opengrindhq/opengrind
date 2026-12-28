## Pattern

Dynamic programming that counts, one kind at a time, with a limit on each kind. It is called bounded knapsack counting.

## Key insight

The finished box one question lower already adds up nearly every way we need. Add the ways that solve none of this kind, and take off the ways that would go over its count.

## Questions that lead there

1. Show `question`. Which mixes score exactly 7? Why does it not matter which question of a kind you solve?
2. Suppose you know the ways to score every total with the first kind alone. How does that help when the second kind arrives?
3. With no kinds at all, which totals can you score, and in how many ways?
4. For one total, what are the choices for the new kind? What does each choice leave for the kinds before?
5. Show `every-count`, then step through it. What does the blue box stand for? What does each orange box stand for?
6. When two questions of a kind would fit but there is only one, what changes?
7. Look at the last two steps. Which orange boxes were added both times?
8. So which finished box could stand in for them? What does one more question do to each way it counts?
9. Which of those ways can't take one more question? What total did they start from in the row above?
10. Show `one-ready-box`, then step through it. Why is the crossed box taken off?
11. Why must the totals be filled from low to high?
12. What happens if nothing is ever taken off? Show `no-limit`, then step through it.

## Traps

- **Letting a kind run out of questions and still using it.** Ask how many times a kind with one question can be solved. Let them run `one-question-cap`.
- **Taking off the wrong box.** Ask how many questions the ways taken off would have solved: it must be one more than the count. Let them run `one-point-hit`.
- **Reading the ready box from the row above.** Ask how many questions of a kind that lets you solve. Let them run `many-ones`.
- **Filling the same row while still needing the old one.** Ask whether the number taken off is from before or after this kind. Let them run `example-1`.
- **Joining two kinds that are worth the same points.** Ask whether they are still different kinds. Let them run `twin-kinds`.
- **A remainder below zero.** Ask what the language gives for the remainder of a negative number, and what to add first.

## Prerequisites

- Arrays, and a loop inside a loop.
- Counting ways by building on the counts for smaller totals.
- Taking a remainder at each step to keep numbers small.
