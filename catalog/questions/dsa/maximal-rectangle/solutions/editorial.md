## Check every rectangle

A single 0 spoils every rectangle that covers it. The best one could have any shape and sit anywhere.

The simplest way is to try them all. Pick a top-left corner and a bottom-right corner, then check that every cell between them is a 1. The picture below does this on the first example, one top-left corner at a time.

<figure data-figure="every-corner"></figure>

No rectangle is skipped, so the answer is right. But a 200 by 200 grid has about 400 million rectangles, and most cover thousands of cells. With R rows and C columns that is O(R³C³) time and O(1) space.

## Try every span of columns under each row

The slow way counts the same 1s again and again. We can count them once if we fix the bottom row.

Call that row the floor. For each column, count the 1s stacked straight up from the floor, stopping at the first 0. That count is the column's height. When the floor moves down a row, a 1 adds one to the height and a 0 sets it back to 0.

<figure data-figure="floors"></figure>

Now a rectangle on this floor is a run of neighbouring columns. It is as wide as the run, and as tall as the shortest column in it. So try every run on every floor, keeping the shortest height as the run widens.

<figure data-figure="every-run"></figure>

Every rectangle has a bottom row, so it is measured on that floor. But C columns have about C²/2 runs. That is O(RC²) time and O(C) space for the heights.

## Close bars on a stack, one row at a time

Take the best rectangle on a floor. Its height is that of its shortest column, and it can't get any wider. So we don't need every run. **For each column, one measurement is enough: its full height, stretched as far as it fits both ways.**

What stops the stretch is a shorter column on each side. One walk from left to right finds both. Keep the columns that can still grow on a stack. When a column arrives, close every waiting column that is at least as tall:

- **On the right,** the arriving column stops it. The rectangle ends just before.
- **On the left,** the column now on top of the stack stops it. The rectangle starts just after. If the stack is empty, it starts at column 0.

Then the arriving column goes on the stack. After the last column, a height of 0 closes whatever is left. In the picture below, watch the last floor. Column 2 is shorter than column 1, so its rectangle reaches back over it.

<figure data-figure="close-columns"></figure>

The heights on the stack always rise from bottom to top, so this is called a monotonic stack.

### Why nothing is missed

Look at the columns between the new top of the stack and the arriving one, apart from the closed one. They were closed earlier because they were at least as tall. So the rectangle fits under all of them.

An equal column closes the one before it too early, and that rectangle comes out narrow. But the later one reaches back over both, so the full width is still measured.

The last picture is the same run beside every run on every floor. Each closed column settles all the runs it holds down. They are no taller and narrower, so none can win.

<figure data-figure="settled"></figure>

Two slips break this:

- **Stopping at the last column.** The columns still on the stack are never measured. On the second example, `0 1 1`, the code returns 1. The answer is 2.
- **Starting at the column left on the stack,** not one after it. That column is shorter, so the rectangle takes in cells that aren't 1s. On the first example the code returns 6. The answer is 4.

### Cost

On each floor, a column goes on the stack once and comes off once. So this is O(RC) time: 40,000 measurements for a 200 by 200 grid, where trying every run takes about 4 million. The heights and the stack hold one entry for each column, so it is O(C) space.
