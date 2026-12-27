## Pattern

A bottom-up walk that gives every folder a label built from its subfolders' labels, with a hash map to look labels up and count them.

## Key insight

Two folders are identical when their subfolders have the same names and the same labels. So once the subfolders are labelled, one short text settles the folder above. Nothing below is walked again.

## Questions that lead there

1. Show `question`. Which folders here hold the same things as another folder? Do their paths help you see it?
2. How would you find the matches with no cleverness at all? What work would be repeated?
3. Is it enough to compare the names of the subfolders? Show `names-only`, then step through it.
4. Suppose you already knew which subfolders are identical. What is left to check for two folders?
5. So what could stand for everything inside a folder? What stands for an empty one?
6. Which must be labelled first, a folder or its subfolders? Show `labels`, then step through it.
7. Why do two of the folders called rock share a label, and the third does not?
8. Every label is counted. Which folders have to go? Show `delete`, then step through it.
9. Why does the walk never look inside a deleted folder?
10. After the deletion, two folders that were different may look the same. Why do they stay?

## Traps

- **Comparing names only.** Two folders can hold the same names and still differ one level down. Let them run `names-only-trap`.
- **Counting empty folders.** All empty folders are alike, but none may be marked. Let them run `three-empty-roots`.
- **Forgetting to put the names in order.** The same subfolders can come in a different order in the paths. Let them run `unsorted-children`.
- **Walking into a deleted folder.** Everything inside goes with it, even an empty folder. Let them run `two-identical-roots`.
- **Deleting again until nothing changes.** The deletion runs once, on the folders as they were. Let them run `example-4`.

## Prerequisites

- Recursion over a tree where a node can have any number of children.
- Hash maps, for looking up a text and for counting.
