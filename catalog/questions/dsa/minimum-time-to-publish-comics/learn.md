## Pattern

A two-stage simulation. A min-heap picks the printer that finishes next, and a look back `binders` places finds the binder that is free next.

## Key insight

Always print on the machine that would finish first, so every comic is printed as early as it can be. Every binding takes the same time, so binders come free in the order they were taken. The comic at place `j` gets the binder of the comic `binders` places before it.

## Questions that lead there

1. Show `question`. With one comic, which printer do you use, and when is the comic bound?
2. What do you need to remember about each machine to place the next comic?
3. A comic is printed at 6, and the first binder is free at 7. When does binding start?
4. Show `every-machine`, then step through it. How many machines does each comic ask?
5. How many questions is that for 100,000 comics and 10,000 machines of each kind?
6. After one comic is placed, how many printers have a new finish time?
7. What keeps the smallest item of a changing group ready? Show `print-order`, then step through it.
8. Two printers are idle and one is slow. Which one should get the comic? Step through `idle-printer` to see the wrong choice.
9. Two comics start binding at 2 and at 4. Which one ends first? Is that always so?
10. So with two binders, whose binder does each comic get? Show `bind-order`, then step through it.
11. In `bind-order`, why does comic 2 not wait, while comic 3 does?

## Traps

- **Giving the comic to the printer that is idle first.** Ask: "It is idle now, but when would it be done?" Let them run `example-4`.
- **Forgetting that binders can be busy.** Ask: "One binder has three comics to bind. Can they all start as soon as they are printed?" Let them run `one-binder-queue`.
- **Starting to bind before the comic is printed.** Ask: "The binder is free at 10, and the comic is printed at 18. When does binding start?" Let them run `sparse-printer`.
- **Looking back one place too few.** Ask: "There are two binders, and two comics are ahead. Whose binder is free first?" Let them run `example-1`.

## Prerequisites

- A min-heap: adding an item, and removing the smallest.
- Simulating machines by the minute each one is free again.
