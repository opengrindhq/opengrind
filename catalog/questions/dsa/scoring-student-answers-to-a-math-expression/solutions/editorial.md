## Collect the values of every stretch

The correct value is easy to work out. The 2-point answers are the hard part: an answer earns 2 if *any* way of putting in brackets gives it.

The direct plan is to list every way, work out its value, and look for each answer among them. But the ways grow very fast. An expression with 15 operators has 9,694,845 of them. Many repeat the same small sums, and many end at the same value.

So don't place brackets. Ask which operator runs last. The picture below shows both choices for the first example.

<figure data-figure="last-one"></figure>

By the time the last operator runs, each of its sides has become one number. So a value of the whole is a value of the left side joined with a value of the right side. Each side is a shorter stretch of the same expression, and it can be split in the same way.

There are few stretches: 16 numbers have only 136. So work each one out once, from short to long, and keep the set of values it can make. The set drops repeats, which is fine here. We only need to know whether a value can be made, not in how many ways.

The picture below fills the table for `2*3+4*5`. Watch the blue and orange cells: both sides are always ready before they are needed.

<figure data-figure="stretches"></figure>

Solving every stretch from its shorter stretches is called interval DP.

### Find the correct value

The table can't say which of its values is the correct one. Find that in a separate pass. A times sign grows the current product. A plus sign finishes it, so it goes into the total.

<figure data-figure="correct-value"></figure>

### Score the answers

Now each answer needs two checks, in this order: is it the correct value, and if not, is it in the set?

<figure data-figure="scoring"></figure>

The order matters because the correct value is in the set too. Check the set first and nobody ever earns 5. The first example then gives 4 instead of 7.

### Why nothing is missed

Every way of grouping a stretch has exactly one operator that runs last. We try each operator in that place, with every pair of values from its two sides. So every grouping's value is found, and every value we find has a grouping behind it.

Going only from left to right is not enough. On `2*3+4*5` that gives 50, but 70 is worth 2 points as well: `2*((3+4)*5)`.

### Cost

Call the count of numbers `n` and the most values one stretch can make `V`. There are O(n²) stretches with up to `n - 1` splits each, so O(n³) splits. A split joins at most `V × V` pairs. That is O(n³ · V²) time, and O(n² · V) space for the sets. Scoring adds one lookup for each answer.

Values can pass 32 bits, since sixteen nines multiply to about 1.85 × 10¹⁵. Use 64-bit integers.

No answer is above 1001, so you may also drop every larger value, which keeps `V` small. A large value can only come back down by being multiplied by 0. That gives 0, and the stretch can make that 0 without large values. Start from the part that makes 0. Add the other numbers between times signs first, which gives at most 135 each time. Then multiply outward from that 0.
