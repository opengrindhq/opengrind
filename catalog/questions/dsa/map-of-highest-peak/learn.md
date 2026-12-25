## Pattern

Breadth-first search from many starts at once, one height per layer.

## Key insight

Height starts at zero at the water and gains at most one per step, so the nearest water limits each land cell. Start all the water in one queue. Cells leave it from lowest to highest, so the first cell to reach a neighbour sets that neighbour's lowest limit.

## Questions that lead there

1. Show `question`. The land beside the water is 1 high. Why can't it be 2?
2. A land cell is 3 steps from some water. How tall can it be, and why?
3. Now there are two water cells, 4 steps and 1 step away. Which limit decides? Show `limits`, then step through it.
4. Every cell now stands at its limit. Why can't two neighbours differ by 2?
5. How many counts is that for a 1000 by 1000 map, half of it water?
6. Which cells know their height before any work starts?
7. Suppose the heights spread from one water cell only. Show `one-water`, then step through it. Where does it break the rule?
8. So which cells should be in the queue at the start? Show `spread`, then step through it.
9. Look at the colours in the queue. Why can no cell taken off later lower a height already given?

## Traps

- **Measuring to the first water only.** Ask: "How tall is the cell that touches the other water?" Let them run `two-waters`.
- **One pass over the grid.** Ask: "When the pass fills the top-left corner, which water has it seen?" Let them run `bottom-right-water`.
- **Giving the height when a cell leaves the queue.** Ask what happens when two neighbours both reach the same cell before it leaves.
- **Counting to every water cell.** It gives the right heights, but too slowly. Let them run `large-dense-map`.

## Prerequisites

- A queue: cells join at the back and leave from the front.
- Reading a grid as cells with up to four neighbours.
