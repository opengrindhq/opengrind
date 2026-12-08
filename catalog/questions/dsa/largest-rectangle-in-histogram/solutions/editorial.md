## Widen from every start bar

Pick a bar as the start of a rectangle. Walk right, keeping the shortest bar seen so far. After each step, the rectangle from the start to here is as tall as that shortest bar, so measure it and keep the largest area.

Every rectangle begins at some bar, so trying every start finds the best one. Each start takes up to n steps, so this is O(n²) time and O(1) space. It is correct, but with 100,000 bars it does billions of steps and is too slow.

## Close rectangles with a stack of rising bars

Walk the bars once and keep a stack of bars whose heights rise, each with the position where it could first reach back to. When a bar shorter than the stack's top arrives, the top bar cannot grow any further to the right, so pop it. Its rectangle runs from its start up to the position before the arriving bar, and its height is its own. Then the arriving bar takes over the start of the popped bars.

Add a zero-height bar at the end so every bar is popped. Each bar is pushed and popped once, so this is O(n) time and O(n) space.

Take the first example, `4 2 3`. Each row shows the stack of (start, height) pairs after that step.

| Bar | Height | Stack after | Rectangle closed |
|---|---|---|---|
| 0 | 4 | (0, 4) | none |
| 1 | 2 | (0, 2) | the bar of height 4: 4 times 1 is 4 |
| 2 | 3 | (0, 2), (2, 3) | none |
| end | 0 | (0, 0) | the bar of height 3: 3 times 1; then height 2 over three bars: 2 times 3 is 6 |

The largest rectangle is 6, from the height 2 bar spanning all three bars.
