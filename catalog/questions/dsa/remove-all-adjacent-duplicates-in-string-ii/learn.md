## Pattern

Read the string once and keep a record of the letters you have kept, grouped by how many copies sit in a row at the end.

## Key insight

Removing a group only joins the letters on either side of it, and those are the last kept letters. So you only ever need to check the end of what you have kept, and the groups there tell you whether a new run has formed.

## Questions that lead there

1. If you delete one group, which letters end up next to each other?
2. After a deletion, could the new neighbours form a group of k? Where are they in what you kept?
3. How would you know how many copies of the last kept letter sit at the end?
4. What should you record about each kept letter so that you know when to remove it?
5. What does the record look like after a group of k is removed?

## Traps

- **Deleting runs from the original string.** Ask what happens when two short runs meet after a longer one goes. Let them run `merge-after-removal`.
- **Forgetting the group left behind.** Ask how many equal letters sit at the end right after a group is removed. Let them run `nested-pair`.

## Prerequisites

- Strings and walking through one in order.
- Keeping a growing list and changing its end.
