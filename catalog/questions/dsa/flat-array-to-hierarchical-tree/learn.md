## Pattern

Group children by parent id in one pass, then walk the tree depth-first from the root, with a stack of what is still to write.

## Key insight

An object names its parent, so one pass can put every object in its parent's list. After that, an id on the stack stands for the whole text of its branch. Taking it off means writing the id and putting the rest of its text back on.

## Questions that lead there

1. Show `question`. Which object is the root, and how can you tell from the parent ids alone?
2. We want to write object 5. Does anything in object 5 say who its children are? Where is that written?
3. How would you find the children of one object with nothing clever? How many reads is that for 100,000 objects?
4. Each search reads every parent id. What could you keep, so that one pass is enough?
5. Object 7 comes before its parent, 8. Is that a problem? Show `file-children`, then step through it.
6. In what order are the children in each list? Did we have to sort anything?
7. Now write the text. After `5[8[7]`, what is still to be written, and how would you remember it while you were busy below 8?
8. Show `write-tree`, then step through it. Read the stack from the top down. What does it spell?
9. Why does `]` go on before the children, and the first child go on last?
10. What would a recursive walk do on one line of 100,000 objects?

## Traps

- **Taking the first object as the root.** Ask what makes an object the root. Let them run `root-last-trap`.
- **Pushing the children first to last.** Ask which one comes off the stack first. Let them run `reversed-siblings`.
- **Adding an object only when its parent has been read.** Ask what happens to a child that comes before its parent. Let them run `chain-reversed`.
- **Writing brackets for every object.** Ask how an object with no children is written. Let them run `example-2`.
- **Walking with recursion.** Ask how many calls are open at the bottom of one line of 100,000 objects. No test here catches it, because the tests allow a very deep call stack. With default settings, Python stops at about 1,000 nested calls.

## Prerequisites

- Trees: a root, parents and children.
- Hash maps, for finding a list by its key.
- A stack: the last item put on is the first taken off.
