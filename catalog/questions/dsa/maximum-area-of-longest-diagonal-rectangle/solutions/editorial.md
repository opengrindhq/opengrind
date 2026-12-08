## Compare squared diagonals in one pass

The diagonal of a `length × width` rectangle is the square root of `length² + width²`. Square root only stretches the order of its input, so two rectangles compare the same way whether we compare the diagonals or the sums `length² + width²`. Use the sums: they are whole numbers, and there is no rounding to worry about.

Walk through one pass with a best sum and a best area. For each rectangle, compute its sum and its area. Keep it if its sum beats the best sum. If its sum ties the best sum, keep it only when its area is larger. At the end, return the best area.

Take `[[2, 9], [6, 6], [1, 1]]`. The sums are 85, 72 and 2. The first rectangle has the largest sum, so its area, 2 × 9 = 18, is the answer.

The pass looks at each rectangle once: O(n) time and O(1) space.
