## Pattern

Sort the values, then carry one run along: move its start up one value at a time, and move its end forward while the range is at most `k`.

## Key insight

Count what stays, not what goes. Any value between the smallest and the largest kept value stays for free, so a best set to keep is a run of neighbours in sorted order. When the start moves up, every value that fitted still fits. So the end of the run never moves back.

## Questions that lead there

1. Show `question`. What do you have to return, and what must be true of the elements left?
2. If you keep some values, which two decide the range?
3. Show `between` up to the two ends. We keep -2 and 8. Which other values can stay at no cost, and why?
4. What order would put all the kept values side by side? Now show the sorted row.
5. So what are you looking for in the sorted list, and how does its length give the answer?
6. Take one value as the start of a run. When do you stop walking right, and why is it safe to stop there?
7. Show `every-start`, then step through it. What does a crossed-out cell mean?
8. The walk from -7 passed -2, 3 and 3. When the start is -2 instead, do you need to check them again?
9. Could the end of the run ever need to move back when the start moves up?
10. Show `slide`, then step through it. Which cells are checked now, and which are carried over?
11. There is a loop inside a loop. How many times does the end of the run move in total?
12. Show `remove-largest`, then step through it. Which value should have gone?

## Traps

- **Always removing the largest value.** Ask: "Which value is out of place in this list?" Let them run `greedy-trap`, then show the picture of it.
- **Forgetting to sort.** Ask: "Do values that fit together have to sit next to each other in the array?" Let them run `unsorted-trap`.
- **Refusing a range of exactly k.** Ask: "Is a range equal to k allowed?" Let them run `strict-trap`.
- **Counting each value once.** Ask: "Can four copies of 2 all stay?" Let them run `duplicates-mix`.

## Prerequisites

- Sorting a list and reading it in order.
- A pass over a list with two indices that both move forward.
