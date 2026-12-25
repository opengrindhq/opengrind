## Try every slide

The best slide can go in any direction, and nothing in the two pictures says which one it is.

So try them all. Write a slide as `(dr, dc)`: `dr` steps down and `dc` steps right. A minus means up or left. A slide of `n` steps or more pushes everything off the grid, so both numbers run from `-(n - 1)` to `n - 1`. For each slide, count the cells that are black in both pictures, and keep the largest count.

The picture below does this on the last example. Watch where the black cells of `img1` land in `img2`.

<figure data-figure="every-slide"></figure>

The best slide goes up. A loop that starts at 0 never tries it. The next picture shows that mistake on a test where the only match is up and to the left.

<figure data-figure="only-down-right"></figure>

There are `(2n - 1)²` slides, and each one checks `n²` cells. That is O(n⁴) time and O(1) space. For `n = 30` it is about 3 million checks, which is fast enough here. But most of the work is wasted when the pictures are mostly white. It still checks every white cell, for every slide.

## Count the slides that line up

Only black cells can add to an overlap. So take one black cell from each picture and ask which slide puts the first on top of the second. There is exactly one. Its steps down are the second row minus the first row, and its steps right are the second column minus the first column.

Now look at several pairs together. In the first example, three pairs need the same slide.

<figure data-figure="agreeing-pairs"></figure>

That gives the whole answer. **The overlap of a slide is the number of pairs that need it.** So go through the pairs once, count how many need each slide, and keep the largest count. A hash map holds the counts, with the slide as its key.

The picture below runs this on the first example. Going from the orange place to the green cell in `img2` is the slide the pair needs. Watch the count of slide `(1, 1)`.

<figure data-figure="tally"></figure>

Nine pairs need only seven different slides. Slide `(1, 1)` comes up three times, so the answer is 3.

### Why the count is the overlap

Say a slide makes three cells black in both pictures. Each of those cells holds one black cell of `img1` and one of `img2`. So three pairs need this slide, and each adds one to its count.

It works the other way too. A slide moves two different cells to two different places. So two pairs that need the same slide give two different overlapping cells, and nothing is counted twice. If a picture has no black cells, there are no pairs. The largest count stays at its start, 0.

### Traps

- **Dropping the sign.** Up 1 and down 1 are different slides. With `abs(dr)` and `abs(dc)` as the key they share one count. On `full-pictures` that returns 16, but the answer is 9.
- **Packing a slide into one number with no room.** The Java, C++ and JavaScript versions turn `(dr, dc)` into one number. With `dr * n + dc`, two different slides can get the same number. On `random-five` that returns 5, not 4. The code adds 64 to each part and multiplies by 128, so no two slides can meet.
- **Lining up only the first black cells.** They need not be partners. On `first-ones-trap` that gives 1, but another slide gives 2.

### Cost

Say `img1` has `a` black cells and `img2` has `b`. Finding them reads both grids, and then each of the `a × b` pairs takes constant work. That is O(n² + a × b) time.

When both pictures are fully black, `a × b` is `n⁴`, so the worst case is no better than before. With few black cells it is much faster.

The lists hold at most `n²` cells each, and there are fewer than `4n²` slides to count. So it takes O(n²) space.
