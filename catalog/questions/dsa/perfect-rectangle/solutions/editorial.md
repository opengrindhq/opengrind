## Pairwise overlap check

Two conditions decide the question. The total area of the pieces must equal the area of their bounding box, and no two pieces may overlap in a region of positive area. If both hold, the pieces fill the box with no gap, because each unit cell inside the box is covered at most once and the cell counts match.

Checking every pair of pieces for overlap is about 200 million comparisons at the top of the range, so O(n²) time and O(1) extra space.

## Toggle the vertices

A quicker test works without comparing pieces. Walk through the pieces and toggle each one's four vertices in a set: add a point if it is absent, remove it if present. In an exact fill, every interior meeting point is a vertex of an even number of pieces, so it drops out. The only points left are the four outer corners of the bounding box. Add the total area check, and the answer is yes exactly when the set holds those four points and the areas match.

On the first example, the five rectangles `[0,0,2,2]`, `[2,0,4,1]`, `[2,1,4,4]`, `[0,2,1,4]` and `[1,2,2,4]` have areas that add to 16, the area of the 4 by 4 box. Toggling their vertices leaves exactly `(0,0)`, `(0,4)`, `(4,0)` and `(4,4)`, so the answer is true.

Drop the last rectangle, and the areas add to 14. The vertices of the other four no longer pair up either: the points `(1,2)`, `(2,2)`, `(1,4)` and `(2,4)` are left in the set along with the outer four, so the answer is false.

Each rectangle costs four set operations, so O(n) time and O(n) space for the set.
