## Pattern

Dynamic programming over a difference: place the rods one at a time, and keep one best result for each gap between the two posts.

## Key insight

Later rods only change the gap. So of all the ways to reach the same gap, only the one with the tallest shorter post is worth keeping.

## Questions that lead there

1. Show `question`. What must be true of the two posts, and does every rod have to be used?
2. What are the choices for one rod? Show `every-way`, then step through it.
3. How many ways is that for 20 rods?
4. Show `same-gap` up to the two ways. What is the same about the two pairs, and what is different?
5. Which rod would level the left pair? Which would level the right pair? Now show the last rod.
6. Could the left pair ever finish higher than the right one?
7. So for each gap, what is the one number to keep?
8. A rod goes on the taller post. What happens to the gap, and to the shorter post?
9. A rod of 2 goes on the shorter post when the gap is 1 and the shorter post is 0 tall. Which post is the shorter one now, and how tall is it?
10. How do we allow for leaving the rod out?
11. Show `moves`, then step through it. Before each step, ask where the two arrows will land.
12. After the last rod, which box is the answer?

## Traps

- **Forcing every rod onto a post.** Ask: "Is there always an answer that uses every rod?" Let them run `forced-trap`.
- **Biggest rods first.** Ask whether the place of a big rod is safe before the small ones are known. Let them run `skip-trap`.
- **Updating one table in place.** Ask whether a rod could be read back and used a second time. Let them run `single-rod`.
- **Skipping a rod that is longer than the gap.** Ask what happens when the shorter post passes the other one. Let them run `decreasing`.
- **Returning the best entry of any gap.** Ask which gap means the posts are level. Let them run `no-balance`.

## Prerequisites

- Arrays and a single pass over them.
- A hash map, or an array indexed by a number, that holds a best result for each key.
- Why a greedy choice can fail, at least informally.
