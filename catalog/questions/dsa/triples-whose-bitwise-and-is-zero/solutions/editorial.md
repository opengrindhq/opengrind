## Try every triple

One triple is easy to check: take the AND of its three values and see whether it is 0. The trouble is how many triples there are.

The plainest way tries them all. Fix the first two values and take their AND. Then try every third value against it.

The picture below does this for the first example, `nums = [1, 6, 3]`. Watch the first two numbers turn blue, and their row of the table fill in.

<figure data-figure="every-triple"></figure>

It is correct, because no triple is skipped. But `n` values make n³ triples, so this is O(n³) time and O(1) space. A thousand values make a billion triples, which is too slow.

## Count by bit masks with alternating signs

Checking that every column lost its 1 needs all three values at once. The opposite question is easier: which triples keep a 1 in a given column?

A pattern of 1s like that is called a bit mask. A number contains the mask if it has a 1 everywhere the mask does. **A triple's AND contains a mask exactly when all three of its values contain it.** So if `c` values contain the mask, `c × c × c` triples keep it.

<figure data-figure="one-mask"></figure>

### From kept 1s to no 1s

We want the triples that keep nothing. Start with all of them, which is the cube for mask 000. Then take away the cubes for the masks with a single 1.

A triple whose AND has two 1s is now taken away twice, so add the masks with two 1s back. In general, add a cube when its mask has an even number of 1s, and subtract it when the number is odd. The picture below follows what that does to one triple of each kind.

<figure data-figure="signs"></figure>

This is why the method is correct. If the AND has a 1, choose one such 1. The masks inside the AND come in pairs, with that 1 and without it. One of each pair is added and the other subtracted, so the triple counts 0 times. If the AND is 0, only mask 0 is inside it, so the triple counts once. This is called inclusion-exclusion.

### Count the values that contain each mask

There are 2¹⁶ masks. Checking each one against every value would take 65 million steps. We can share the work between masks.

Start with how many values equal each mask. Then take one bit at a time. A mask with a 0 there adds the count of the same mask with a 1 there. These counts are often called superset sums.

<figure data-figure="fold"></figure>

After a bit's pass, each count allows extra 1s in all the bits done so far. After the last pass it allows them everywhere, so it is the count we need. The bit loop must be the outer one. With the loops swapped, a mask adds counts that aren't finished yet, and `[1, 6, 3]` gives the wrong total.

### Add it up

The picture below goes through the masks in order, as the last loop does. Watch the total pass below the answer and come back.

<figure data-figure="add-up"></figure>

### One bit too few

The values go up to 2¹⁶ - 1, so bits 0 to 15 all matter. On `[32768, 0]`, a loop over 15 bits never looks at the 1 in 32768. It returns 1, but the answer is 7. The test `top-bit-trap` catches it.

### Cost

There are 16 passes over 65,536 masks, about a million steps, plus one step for each value. With `b` bits that is O(n + 2^b × b) time. One count is kept for each mask, so the space is O(2^b).
