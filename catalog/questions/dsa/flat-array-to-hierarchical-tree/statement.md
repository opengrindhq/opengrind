A flat list holds objects, each with an id and a parent id. Object `i` has id `ids[i]` and parent id `parent_ids[i]`. The root has parent id `0`. Every other parent id is the id of another object in the list. An object can come before its parent in the list, and the root can be anywhere.

Turn the list into a tree in which each object holds its children: the objects whose parent it is. Children keep the order they have in the list.

Return the tree as text:

- An object with no children is written as its id.
- An object with children is written as its id, then `[`, then the texts of its children separated by commas, then `]`. There are no spaces.

The picture shows the last example, whose text is `5[8[7],3]`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= ids.length <= 10^5`, and `parent_ids` has the same length.
- `1 <= ids[i] <= 10^9`, and all ids are distinct.
- Exactly one parent id is `0`. That object is the root.
- Every other parent id is the id of an object in the list, and following parent ids from any object reaches the root.
- Aim for O(n) time, where n is the number of objects.
