A royal family starts with one king. Over time, members have children and members die. Your class keeps track of the family and lists the living members in the line of succession, the order in which they would take the throne.

The line follows these rules:

- The king comes first.
- A person comes before their own children.
- A person's children come in order of age, oldest first. Each child is followed by that child's whole line before the next child is listed.
- Dead members are left out of the list, but they stay in the family. Their children and grandchildren keep their places in the line.

<figure data-figure="question"></figure>

Implement the class `Succession`:

- `Succession(king_name)` creates a family with one member, the king.
- `birth(parent_name, child_name)` records that `parent_name` has a new child, `child_name`. The child is younger than all of the parent's earlier children. The parent is alive at that time.
- `death(name)` marks `name` as dead. Calling it again for someone already dead changes nothing.
- `get_inheritance_order()` returns the names of the living members, in the line of succession. If everyone is dead, it returns an empty list.

## Constraints

- `1 <= length of king_name, parent_name, child_name, name <= 15`
- All names use lowercase English letters only.
- Every child name is different from every other child name and from the king's name.
- Every `parent_name`, and every `name` passed to `death`, is the king's name or a name that was passed to `birth` before.
- At most `10^5` calls to `birth` and `death` together.
- At most `10` calls to `get_inheritance_order`.
