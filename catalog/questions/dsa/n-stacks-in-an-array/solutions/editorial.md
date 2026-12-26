## Scan the slot array

One array has to act as many stacks. Their values mix, because any stack may take any free slot. So the two hard questions are which slot is free, and which slot is a stack's top.

The simplest way is to scan the slots on every call. Each used slot keeps its value, the number of its stack, and its order: how many values were stored before it. `push` reads from slot 0 until it meets a free slot. `pop` reads every slot and picks the newest one of its stack.

The picture below runs the first example, one call per step. Watch how much each `pop` reads.

<figure data-figure="scan"></figure>

It is correct, because the newest value of a stack is its top. But each call can read all S slots, so it takes O(S) time. With 1,000 slots and 100,000 calls, that is up to 100 million reads. The slots take O(S) space.

## Free slot chain

Both scans look for something we already knew. We knew which slot was free when a `pop` emptied it. We knew what was below each value when we pushed it. **So let each slot remember one more number, `next`: the slot that comes after it.**

In a stack, `next` is the slot just below. `top[m]` is where stack `m` starts. The free slots have no use for that number yet, so we link them the same way. `free` is where their chain starts. This is called a free list.

- `push` takes the slot at `free` and moves `free` to that slot's `next`. It then puts the slot on top of stack `m`.
- `pop` takes the slot at `top[m]` and moves `top[m]` to that slot's `next`. It then puts the slot at the front of the free chain.

The picture below runs the same calls. Watch slot 2: it leaves the free chain, comes back, and goes to another stack.

<figure data-figure="chain"></figure>

A `next` of `-1` ends a chain. So `free` at `-1` means the array is full, and `top[m]` at `-1` means stack `m` is empty. The second example meets both.

<figure data-figure="chain-full"></figure>

### Why it's correct

Every slot is on exactly one chain: the free chain, or one stack's. A call that succeeds moves one slot from the front of one chain to the front of another. Any other call moves nothing. So that stays true. That is why `push` fails only when no slot is free.

A stack only changes at its front, so its chain runs from the newest value to the oldest. The front is always the top.

The order of the writes matters. A slot has one `next`, so read the old one before you write the new one. Otherwise the rest of the chain is lost.

### Two shortcuts that fail

Giving each stack an equal part of the array needs no links. But a busy stack then can't use the free slots of an idle one. On `fixed-split-trap`, the third push is refused with half the array free.

<figure data-figure="fixed-parts"></figure>

Handing out slots by counting up needs no free chain. But a slot that a `pop` emptied never comes back. On `no-reuse-trap`, a push is refused although the two slots hold only one value.

<figure data-figure="never-back"></figure>

### Cost

Each call reads and writes a few numbers, however many slots there are. So each call takes O(1) time. Linking the slots at the start takes O(S), and setting every `top` takes O(N). The two numbers per slot and one top per stack take O(N + S) space.
