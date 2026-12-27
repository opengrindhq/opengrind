## Group children under their parent, then walk down from the root

Every object names its parent, but the text needs the opposite: the children of each object. And nothing in an object says who its children are.

The simplest way is to search. To write an object, read the whole list and pick out every object whose parent it is. Then do the same for each child. That gives the right text, but it reads the whole list once for every object. For 100,000 objects that is 10 billion reads, or O(n²) time.

### Find everyone's children in one pass

Each search reads every parent id and throws most of them away. Keep them instead. Hold one list for each parent id, and when you read an object, add it to its parent's list.

The lists sit in a hash map, a store that finds a value by its key in one lookup. Here the key is the parent id. In the picture below, the first two objects come before their parents. Watch where they go.

<figure data-figure="file-children"></figure>

Only the parent's id is needed, so it doesn't matter whether the parent has been read. Reading in input order also puts each list of children in input order. The one object in the list for `0` is the root.

### Write the text from the root down

Writing an object means writing its id, then `[`, its children's texts, and `]`. The trouble is what to do later. While we write one child and everything below it, we must remember the brothers and sisters after it, and the bracket that closes them.

So keep everything still to write on a stack, a list where the last piece put on is the first taken off. An id on the stack stands for the whole text of that object. When it comes off, we write the id and `[`, and put the rest of its text back: its children, the commas between them, and the `]`.

In the picture below, read the stack from the top down at any step. It is the rest of the answer, with each id still to be opened up.

<figure data-figure="write-tree"></figure>

Going to the bottom of one branch before starting the next is called depth-first search.

### Why it's correct

At every step, the text written so far followed by the stack, top first, describes the whole answer. Taking a piece off and writing it keeps that true. So does replacing an id with its brackets and children. When the stack is empty, only the answer is left.

Two near misses give wrong answers, and a third works only while the tree is shallow:

- **Taking the first object as the root.** The root can be anywhere. On `root-last-trap` this returns `9` instead of `6[9,4]`.
- **Pushing the children first to last.** The last one pushed comes off first, so they are written backwards. On `reversed-siblings` this returns `4[1,2,3]` instead of `4[3,2,1]`.
- **Walking with recursion.** A function that calls itself for each child gives the right text. It passes the tests here too, because they allow a very deep call stack. But one line of 100,000 objects needs 100,000 nested calls, and with default settings Python stops at about 1,000. The stack here is an ordinary list, limited only by memory.

### Cost

The first pass adds each object to one list. In the walk, each object goes on the stack once and comes off once, with at most one comma and one `]` of its own. That is O(n) time. The lists hold `n` ids, and the stack and the text hold a few pieces for each object, so the space is O(n).
