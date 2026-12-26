## Record the colors on each rod

The rings of one rod are scattered through the string, so no single stretch of it tells us about a rod.

The simplest way is to take the rods one at a time. For rod 0, read the whole string and note the colors that land on it. Then do the same for rod 1, and so on. That is correct, but it reads the string ten times: 1,000 looks for 100 rings. On each reading, the rings of the other nine rods are looked at and ignored.

Every ring already names its rod. So read the string once, and keep notes for all ten rods as you go.

What must we note? Only which colors a rod has: three yes-or-no answers, one for each color. How many rings it holds, and in what order they came, never matters.

Three yes-or-no answers fit in one small number, the rod's **record**. Red is worth 1, green 2 and blue 4. A record starts at 0 and adds up the colors its rod has. The only way to reach 7 is 1 + 2 + 4, so 7 means all three colors are there.

The picture below runs this on the second example. Each box is one yes-or-no answer, and a blank box is a color the rod doesn't have yet. Watch the record under a rod turn orange when its last box is filled.

<figure data-figure="one-pass"></figure>

### When a color comes twice

A repeated color must not be added again. On `R0R0G0G0B0B0`, plain adding ends at 14, and rod 0 is missed. So the code uses `|=`, called "or", instead of `+=`. It fills a blank box, and leaves a filled box as it is. The picture below reads `B3B3G3`, with two blue rings on rod 3.

<figure data-figure="repeat-color"></figure>

Inside the computer, each answer is one binary digit, or bit, of the record. A number used this way is called a bit mask.

### Why it's correct

Each ring changes one answer on one rod, the one it names. An answer turns to yes only when such a ring is read, and it never turns back. After the last ring, a record of 7 means the rod has all three colors. Any other record has a color missing.

### Two near misses

It is tempting to count the rings on each rod and look for three. The picture below tries that on the same string, `B3B3G3`.

<figure data-figure="count-rings"></figure>

The other slip is stopping one ring early. On `R0G0B0`, the last ring is the one that completes rod 0. The loop has to read the final pair too.

### Cost

For n rings, one pass does a fixed amount of work for each, then checks ten records. That is O(n) time. Ten readings would also be O(n), because ten is fixed, so the saving is a factor of ten and not a better order of growth. It would matter more with more rods. The ten records never grow, so the extra space is O(1).
