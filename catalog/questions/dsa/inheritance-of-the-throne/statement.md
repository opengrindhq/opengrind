A royal family starts with one king. Over time, a family member can have a child, and a family member can die. A dead member stays in the family tree. The only thing a death changes is whether that member appears in the line of succession.

The line of succession is built from the family tree like this. The king comes first. A person is always listed before any of their own children and their descendants. A person's children come in order of age, oldest first, and each child is followed by that child's whole line before the next child is listed. Dead members are left out of the list, but their children and grandchildren are still listed.

Implement the class `Succession`:

- `Succession(king_name)` creates a family with one member, the king.
- `birth(parent_name, child_name)` records that `parent_name` has a new child `child_name`. The new child is younger than all of the parent's earlier children, and the parent is alive at that time.
- `death(name)` marks `name` as dead. Calling it again for someone already dead changes nothing.
- `get_inheritance_order()` returns the living members in the line of succession.

## Constraints

- `1 <= length of king_name, parent_name, child_name, name <= 15`
- All names use lowercase English letters only.
- Every child name is different from every other child name and from the king's name.
- Every name passed to `death` is the king's name or a name that was passed to `birth` before.
- At most `10^5` calls to `birth` and `death` together.
- At most `10` calls to `get_inheritance_order`.
