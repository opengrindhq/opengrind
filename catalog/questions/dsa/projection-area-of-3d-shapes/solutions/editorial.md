## Count the tops, then take row and column maxima

We are given the towers and need the size of their three shadows. The hard part is how much each tower adds to a shadow that other towers fall on too.

### The top shadow

Light from above meets every tower. A tower of height 1 and a tower of height 50 both show as one square. So the top shadow is the number of cells that aren't 0.

### Adding every tower counts too much

For the front shadow, it's tempting to add up all the heights in a row. The picture below tries that on a two by two grid where every tower is 4 high. Watch what happens to a strip when its second tower is added.

<figure data-figure="stacked-towers"></figure>

The sum says each strip is 8 high, but nothing in the grid is taller than 4. Towers in one row stand behind each other. They don't stand on each other.

### One strip, as high as its tallest tower

All towers of a row cast their shadow on the same strip, and every shadow starts at the ground. So the tallest one covers all the others.

The picture below takes the towers one at a time. Orange squares are the ones this tower adds. Purple squares are its shadow on squares that were already dark. A lower tower's shadow is all purple. A taller one adds only the squares above the old strip.

<figure data-figure="one-strip"></figure>

So a row's strip is as high as the row's tallest tower, its **row maximum**. For the side shadow, the light runs along the columns, and the same reason gives the **column maximum**.

### Read a row and a column together

The grid is square, so row `i` and column `i` both have `n` cells. One pass can read `grid[i][j]` for the row and `grid[j][i]` for the column. The same pass counts the row's towers for the top.

<figure data-figure="three-shadows"></figure>

The two maxima start again from 0 in every pass. That is safe because heights are never negative, and an empty row casts a strip of height 0.

### Why it is correct

Every square of the top shadow belongs to one cell, so each tower is counted once. Every square of the front wall belongs to one row. In that row's strip, a square is dark only when some tower reaches it, and the tallest tower reaches every dark one. The side works the same way. So no square is missed or counted twice.

### Near misses

- **Adding every tower.** On `four-by-four-block`, the grid is `[[4, 4], [4, 4]]`. This returns 36, and the answer is 20.
- **Reading rows for both walls.** On `wide-row-only`, the grid is `[[5, 5], [0, 0]]`. The front is 5, but the side is 10, because each column holds a 5. Using the row twice returns 12, and the answer is 17.

### Cost

Each cell is read a fixed number of times: for the top, for its row and for its column. That is O(n²) time. Only three sums and two maxima are kept, so the extra space is O(1).
