## Check every cell

Two things are easy to mix up here. A cell's **value** says whether it is special. Its **position** says how much it adds.

### Testing one value

Start with a single value. Take its digits one at a time, cube each one, and add the cubes up. Call the result the digit cube sum. If it equals the value, the cell is special.

The last digit of a number is its remainder after dividing by 10. Dividing by 10 and dropping the remainder removes that digit. Do both until nothing is left.

The picture below tests the six values of the first example. Watch 153: only the sum after all three digits decides.

<figure data-figure="digits"></figure>

Take the digits from a copy, `rest`, and not from `value` itself. The loop brings `rest` down to 0, and we still need the value to compare with.

A digit of 0 adds 0, so 370 gives 0 + 343 + 27 = 370. It is special too.

### Walking the matrix

No cell affects another. So visit the cells in any order and settle each one on the spot. A special cell adds `i * i + j * j`, and any other cell adds nothing.

The picture below walks the third example. Watch the first cell: it is special, and it adds 0.

<figure data-figure="walk"></figure>

That first cell is why the total alone isn't enough. A total of 0 can mean "a special cell in the corner" or "no special cell". The first must return 0 and the second -1.

So keep a second variable, `found`. It starts as `false` and turns `true` at any special cell. The picture below walks the second example, where it never does.

<figure data-figure="none-special"></figure>

Returning -1 whenever the total is 0 would pass all three examples. The test `single-cell-153` catches it: its only cell holds 153, and the answer is 0.

### Why it's correct

Every cell is visited exactly once. The test on its value is the question's own rule, so no special cell is missed and no other cell is counted. Each special cell then adds exactly what the question says, once.

### Number from 0

The rows and columns are numbered from 0. Here is what happens when they are numbered from 1, on the test `row-with-153`.

<figure data-figure="from-one"></figure>

The test on the value still works. Only the amount added is wrong, so this slip is easy to miss.

### Cost

There are `m * n` cells, and each takes one short step per digit. So the time is O(m · n · d), where `d` is the number of digits, at most 10. For a full matrix that is at most 50,000 small steps. Only a few variables are kept, so the extra space is O(1).

This is the plain approach, and it is also the best one in the worst case. Any cell could be special, so every cell has to be read.

The digit loop can be skipped for big values. Four digits give at most 4 × 729 = 2916, and each further digit allows only 729 more. So no value above 2916 can be special. This saves a little time, but the matrix is small enough without it.
