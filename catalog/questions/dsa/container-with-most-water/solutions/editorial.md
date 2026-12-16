## Measure every pair

Any two walls make a tank, so the simplest method tries every pair. Measure each pair's tank and keep the largest. The picture shows one pair, with a bracket over the gap between them.

<figure data-figure="any-pair"></figure>

Checking every pair is correct, because no pair is skipped. But 100,000 walls make about 5 billion pairs. That is O(n²) time and O(1) space.

## Close in from the shorter end

Every pair is too many, so ask which tanks can be thrown away. Start with the widest tank, between the first wall and the last.

Say the left wall is the shorter one. Every other tank that uses it has a partner closer in. Those tanks are narrower, and no taller. So none can beat the tank just measured, and the left wall can be dropped.

The picture walks the first example. Each pass measures the bracketed tank, keeps the best, then steps past the shorter end. Every wall outside the tank is crossed out.

<figure data-figure="walk"></figure>

Each pass drops one wall, so there are at most n − 1 passes: O(n) time and O(1) space. When the two heights are equal, either end can be dropped, for the same reason.
