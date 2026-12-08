## Split the lists around the left root

The first preorder value is the root. The next preorder value starts the left side, if there is one. Find that value in the postorder list. Everything up to and including it in postorder belongs to the left side, because a side finishes with its own root in postorder. The rest of postorder, minus the final root, is the right side.

So the left side has `index + 1` values. Cut both lists there, build each side the same way, and attach both under the root. This is correct. Each cut uses a search and a copy of the lists, so the work is O(n²) time and space. At 30 nodes that is trivial.

## Look up positions in a map

The search in the first approach always finds the same place, so store each value's postorder position once in a map. Then the tree can be built from index ranges, without copying any list.

For a piece of the tree, keep a start in preorder and a start in postorder, plus its size. The root is the preorder value at the start. If the size is more than one, the next preorder value is the left root. Its postorder position minus the postorder start, plus one, gives the left size. The left piece uses the next `left size` preorder values and the first `left size` postorder values. The right piece takes what remains.

Take `preorder = [6, 4, 5, 8, 7]` and `postorder = [5, 4, 7, 8, 6]`:

| Piece | Preorder start | Postorder start | Size | Root | Left size |
|---|---|---|---|---|---|
| Whole tree | 0 | 0 | 5 | 6 | next preorder value 4 is at postorder index 1, so 1 - 0 + 1 = 2 |
| Left: 4, 5 | 1 | 0 | 2 | 4 | 5 is at postorder index 0, so 0 - 0 + 1 = 1 |
| Right: 8, 7 | 3 | 2 | 2 | 8 | 7 is at postorder index 2, so 2 - 2 + 1 = 1 |

Each value is visited once, and each visit does one map lookup. The work is O(n) time and O(n) space.
