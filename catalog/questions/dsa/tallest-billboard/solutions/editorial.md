## Try every split

Each rod has three choices: the first post, the second post, or neither. That gives 3^n ways to deal the rods. For each one, add up both posts, and if they match, keep the height. This is correct, but with 20 rods it is about 3.5 billion splits: O(3^n × n) time, O(n) space.

## Track the gap between the posts

Only two numbers matter for the rest of the job: how far apart the posts are (the gap), and how tall the shorter post is. The taller post's height is the shorter one plus the gap, so it is never needed on its own.

Keep a table from each reachable gap to the tallest shorter post at that gap. Start with gap 0 at height 0. For each rod, copy the table (the rod can be left out), then try three moves from every entry:

- Put the rod on the taller post. The gap grows by the rod, and the shorter post stays the same.
- Put the rod on the shorter post. If the rod is no longer than the gap, the gap shrinks and the shorter post grows by the rod. If it is longer, the old taller post becomes the shorter one, so the new gap is the rod minus the old gap.

Two splits that reach the same gap with different shorter-post heights are compared, and only the taller shorter post is kept. The answer is the entry for gap 0.

On `[5, 3, 8, 2, 4]`: after rods 5 and 3, the table holds gap 2 with shorter post 3, which means posts of 5 and 3 in the making. Rod 8 then goes on the shorter post, making a gap of 6 with shorter post 5. Rod 2 narrows the gap to 4, and rod 4 closes it: gap 0, height 11. One post is 3 + 8, the other 5 + 2 + 4.

Each rod updates at most one table of size S, the sum of the rods: O(n × S) time, O(S) space. With 20 rods and a sum of 5000, that is about a hundred thousand steps.
