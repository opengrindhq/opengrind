## Scan for each cut's neighbour

Every piece is a rectangle made from one horizontal strip and one vertical strip. A horizontal strip is the gap between two neighbouring horizontal cuts, with the top and bottom edges counted as cuts. Vertical strips work the same way. The biggest piece is therefore the widest horizontal strip times the widest vertical strip.

To find the strip that ends at a cut, scan every cut and every edge for the nearest one before it. That is correct, but scanning for each cut costs O(n²) for n horizontal cuts and O(m²) for m vertical ones. With 100,000 cuts in a direction, that is far too slow.

## Sort, then scan the gaps

Sorting puts the cuts in order, so each strip is just the distance from one cut to the next. Walk the sorted list once and keep the widest gap. Do the same in the other direction, multiply the two widest gaps, and reduce modulo 10^9 + 7. The product can reach about 10^18, so take the remainder only after the multiplication. Sorting costs O(n log n + m log m) time and O(n + m) space; the walk itself is linear.

On the first example, `h = 10`, `w = 8`, horizontal cuts 4, 1, 7, and vertical cuts 6, 2:

- Horizontal points with edges, sorted: 0, 1, 4, 7, 10. Gaps: 1, 3, 3, 3. Widest: 3.
- Vertical points with edges, sorted: 0, 2, 6, 8. Gaps: 2, 4, 2. Widest: 4.
- Answer: 3 × 4 = 12.
