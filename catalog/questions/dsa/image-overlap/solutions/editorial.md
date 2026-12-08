## Try every slide

A slide moves every black cell of the first picture by the same amount, `(dr, dc)`. Try each slide from one full width up or left to one full width down or right, and count the cells that are black in both pictures after it. Keep the largest count.

There are about `(2n - 1)²` slides, and each one checks `n²` cells, so this is O(n⁴) time and O(1) space. With `n` at most 30 that is a few million checks, which is quick enough for these limits.

## Count the slides that line up

Take one black cell `a` from the first picture and one black cell `b` from the second. The slide that puts `a` on top of `b` is `b - a`. Every pair of black cells gives one slide, and each slide counts how many pairs agree on it. A slide that lines up `k` pairs makes `k` cells overlap, so the answer is the largest count.

Count the slides in a hash map. If `a` black cells and `b` black cells exist, there are `a × b` pairs, so the time is O(a × b) and the space is O(min(a × b, n²)), because at most (2n - 1)² different slides exist. The time is never more than O(n⁴), and it is much faster when the pictures are sparse.

Take the first example. The first picture has black cells at (0,0), (1,0) and (1,1). The second has black cells at (1,1), (2,1) and (2,2). Pairing each one from the first with each one from the second gives nine slides. The slide (1,1) appears three times: (0,0) lands on (1,1), (1,0) lands on (2,1), and (1,1) lands on (2,2). Every other slide appears once. The answer is 3.
