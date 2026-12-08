A garden has some trees standing at fixed spots. The owner wants a fence that goes around all of them. The fence is the boundary of the smallest convex shape that contains every tree. A convex shape has no dents: a straight segment between any two of its points stays inside it.

Return the trees that stand on the fence. That includes a tree that sits on a straight stretch of the fence between two other trees. A tree strictly inside the shape is not on the fence. If all the trees lie on one straight line, the fence is the segment between the two end trees, and every tree is on it.

Each tree is given as `trees[i] = [x, y]`, its position. Return the positions of the trees that stand on the fence, each as a list `[x, y]`, in any order.

## Constraints

- `1 <= trees.length <= 3000`
- `trees[i].length == 2`
- `0 <= x, y <= 100`
- Every position is different.
