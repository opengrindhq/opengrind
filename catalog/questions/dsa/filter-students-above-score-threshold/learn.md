## Pattern

One pass that copies the items passing a check into a new list, known as filtering.

## Key insight

Leave the input alone and collect the names that belong. Nobody moves, so one check per student is enough, and adding at the end keeps the order.

## Questions that lead there

1. Show `question`. How do you find the score of the student called `jen`?
2. Which of these five belong in the answer? What about the one with exactly 80?
3. Say you delete everyone who misses out. What happens to the students after the gap? Show `deletions`, then step through it.
4. If all 100,000 students miss out, how much moving is that?
5. What goes wrong if you move on after every deletion? Show `skipped`, then step through it.
6. Both problems have one cause. What are we changing while we read it?
7. What could you build, if you never touch the input? Show `collect`, then step through it.
8. Why do the names come out in the right order?

## Traps

- **Letting in exactly 80.** Ask what "above" says about a score equal to 80. Let them run `single-at-80`.
- **Skipping after a deletion.** Ask who stands at this place now. Let them run `falling-scores`.
- **Sorting by score first.** Ask which order the answer must be in. Let them run `mixed-order`.
- **Returning the scores.** Ask what the question wants back. Let them run `single-above`.

## Prerequisites

- Lists, and reading one by position.
- A loop with an `if` inside it.
