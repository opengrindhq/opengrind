## Pattern

Geometry by cases, with a fixed look back. Work out which earlier moves a new move can meet first, then test only those with comparisons.

## Key insight

The path always turns left, so the last few legs stand like walls around everything older. A new leg can only meet the leg three, four or five back first, and a few lengths say which one is ahead and how far away it is.

## Questions that lead there

1. Show `question`. The walker turns east now. Can the path meet itself on this leg?
2. How would you check any path with no cleverness at all? Show `every-metre`, then step through it.
3. How many points is that for legs growing from 1 to 100,000?
4. Can the first three legs ever meet? Which leg is the first that could?
5. Show `walls-ahead` with only the legs behind the walker. The walker comes up the dashed line and turns west. What decides which leg is in the way?
6. Low down, which leg is ahead, and how far away is it? Show that part.
7. What changes higher up, level with the top, and above it? Show each part once they have answered.
8. So how many earlier legs does each new leg need? Show `turning-in`, then step through it, and ask what stands ahead before each step.
9. What must be equal for the new leg to run into the end of the leg four back? Show `same-line`, then step through it.
10. Can a leg too short for the leg three back still meet something? Show `from-outside`, then step through it.

## Traps

- **Only the leg three back.** Ask: "The last leg here is 1 long. Is there anything on its own line?" Let them run `trap-fourth-only`.
- **Forgetting the leg five back.** Ask: "The leg three back is out of reach. Is anything nearer?" Let them run `wrap-five-back`.
- **Only asking if the new leg is long enough.** Ask: "The leg before it was longer still. Where does the new leg start?" Let them run `increasing-spiral`.
- **Missing a touch.** Ask: "Does a path that lands exactly on its start count?" Let them run `unit-square`.

## Prerequisites

- Points on a grid, and which way each direction moves.
- Testing a few separate conditions in one loop.
