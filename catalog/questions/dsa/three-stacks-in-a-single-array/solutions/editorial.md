## Shared array with a free list

Three stacks have to live in one array, and we don't know how big each will get. One stack may take every push while the other two stay empty.

The first idea is to cut the array into three equal blocks, one for each stack. The picture below runs it on six operations that all use stack 0.

<figure data-figure="blocks"></figure>

Two pushes are lost while four slots sit free. So any stack must be able to use any free slot.

That mixes the values of the three stacks. Now we need two things: a free slot for each push, and the slot below the top for each pop. We could store each value's stack number beside it and scan the array for both. But a scan can read all `n` slots, and there are `n` operations. For 100,000 operations, that is up to 10 billion reads.

A scan looks for something we already knew. We knew the slot below when we pushed on top of it. We knew a slot was free when a pop emptied it. **So let each slot remember one more number, `next`: the slot that comes after it.**

In a stack, `next` is the slot just below. `top[s]` is the slot holding the top of stack `s`, the front of its chain. A free slot has nothing below it, so its `next` can name another free slot instead. `free` is the first of them. A chain of free slots like this is called a free list.

- **Push:** take the slot at `free`, and move `free` to that slot's `next`. Store the value. Set the slot's `next` to the old top, and make the slot the new top.
- **Pop:** take the slot at `top[s]`, and record its value. Move `top[s]` to that slot's `next`. Then put the slot at the front of the free chain.
- **Pop from an empty stack:** `top[s]` is -1, so record -1.

The picture below runs the fourth example. Watch slot 1. It leaves the free chain for stack 0, comes back, and then goes to stack 1.

<figure data-figure="chain"></figure>

### Why it's correct

Every slot is always on exactly one chain: the free chain, or one stack's. An operation moves one slot from the front of one chain to the front of another, or moves nothing.

So a stack only changes at its front. Its chain runs from the newest value to the oldest, and the front is always the top. A push always finds a free slot, because there are at least as many slots as pushes.

The order of the writes matters. A slot has only one `next`, so read the old one before writing the new one. If a push links the slot to the old top first, `free` follows the wrong arrow. On `example-2`, that version records 30 and then -1, not 30 and then 20.

### Is giving slots back needed?

Not to pass here. With one slot for each operation, we could take a new slot for every push and never run out. But then a popped slot is wasted. With the free chain, the slots in use are only those that hold a value now. So the same code would work in a smaller array, as long as the three stacks never hold more values than it has slots.

### Cost

Each operation reads and writes a few numbers, so it takes O(1) time. Linking the slots at the start takes O(n). For `n` operations, that is O(n) time in all. The array keeps two numbers for each of its `n` slots, so it takes O(n) space.
