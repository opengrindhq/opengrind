Each object in a flat list has an id and a parent id. Object `i` has id `ids[i]` and parent id `parent_ids[i]`. The root has parent id `0`. Every other parent id is the id of another object in the list.

Turn the list into a single tree in which each object holds its children: the objects whose parent it is. Children keep the order they have in the input.

Return the tree as text. Write an object's id. If it has children, follow the id with `[`, then the texts of its children separated by commas, then `]`. An object with no children is just its id. For example, an object with id `3` whose only child has id `8` is written `3[8]`.

## Constraints

- `1 <= ids.length <= 10^5`, and `parent_ids` has the same length.
- `1 <= ids[i] <= 10^9`, and all ids are distinct.
- Exactly one parent id is `0`. That object is the root.
- Every other parent id is the id of an object in the list, and following parent ids from any object reaches the root.
- Aim for O(n) time, where n is the number of objects.
