## Pattern

Two walks over a pair of lists, one from each end. Each walk puts a limit on where the change happened.

## Key insight

Readings before the drop match straight across, and readings after it match one place apart. The first mismatch from the front gives the latest drop, and the first mismatch from the end gives the earliest.

## Questions that lead there

1. Show `question`. If sensor 1 dropped a reading, how does its list compare with sensor 2's?
2. Which of its readings can we never check?
3. How would you test one sensor with no cleverness at all? Show `every-drop`, then step through it.
4. How many comparisons is that for two equal lists of 100,000 readings?
5. Show `two-limits` up to the blue cells. What do all the rows that drop later have in common?
6. One blue reading is wrong. Which rows does that rule out? Now show the later drops.
7. What does a wrong reading among the moved ones rule out? Show the earlier drops.
8. How can you find both limits without the grid? Show `two-walks`, then step through it.
9. Sensor 1 fits. Can you answer 1 yet? Show `both-fit`.

## Traps

- **Stopping once sensor 1 fits.** Ask what the other sensor's check says. Let them run `equal-readings`.
- **Trusting one match after the lists part.** Ask about the readings after it, and about the other sensor. Let them run `zero-middle`.
- **Asking for exactly one drop position.** Equal readings in a row can leave several. Let them run `example-4`.
- **Comparing one place apart from the very front.** Readings before the drop have not moved. Let them run `example-1`.

## Prerequisites

- Arrays, and a single pass over two of them at once.
- Reading one list at index `j` and another at `j + 1` without running off the end.
