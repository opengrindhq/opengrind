## Most-counted cells first

A matrix has a huge number of submatrices, and one decrement changes many of them at once. So it is hard to see which cell deserves it.

The direct way is to add up every submatrix, then try each cell for each decrement. A 500 by 500 matrix has about 15.7 billion submatrices, and `k` can be `10^12`. That can never finish.

### Add up by cell instead

Turn the sum around. Don't ask what each submatrix adds up to. Ask how many submatrices hold each cell.

The picture below does this for the row 3, 1, 4. Watch the count under each cell.

<figure data-figure="by-cell"></figure>

The middle cell has the smallest value but the largest count. One unit off it saves 4. One unit off either end saves only 3. A cell's **value** says how many units you can take. Its **count** says what each unit saves.

### Count without listing

We can't list the submatrices of a large matrix, but we don't need to. A submatrix is fixed by its top-left and bottom-right corners.

To hold the cell in row `i` and column `j`, it must start at that cell or further up and left. That gives `(i + 1) × (j + 1)` places. It must end at that cell or further down and right, which gives `(n - i) × (m - j)` places. Any start goes with any end, so multiply the two.

The picture below counts every cell of the fourth example this way. The places to start are blue and the places to end are orange.

<figure data-figure="corners"></figure>

### Spend from the largest count down

Taking a unit never changes any count, so each unit off a cell saves the same amount. Sort the cells by count, largest first. Take as many units as each cell has until the decrements run out.

The picture below spends 8 decrements. Compare the count, not the value, of each cell with the ones after it.

<figure data-figure="spend"></figure>

Always taking the choice that saves most right now is called a greedy algorithm.

### Why it can't be beaten

Suppose a plan takes a unit from a cell with a smaller count while a cell with a larger count still has units. Move that unit to the larger count. The plan uses the same number of decrements and saves more. So a best plan never skips a larger count.

Sorting by value fails on this. With the row 5, 1, 1 and one decrement (`wide-row-trap`), it takes the unit off the 5 and saves 3. The middle 1 saves 4, so the answer is 18, not 19.

The grand total can be far larger than `10^9 + 7`. Take the remainder of the total only. A count can also pass `10^9 + 7`, so sort by the full count, never by its remainder.

### Cost

Counting takes constant work for each of the `nm` cells. Sorting them takes O(nm log(nm)) time, which is the largest part. The list of cells takes O(nm) space. `k` doesn't matter, because each cell gives up all its units in one step.
