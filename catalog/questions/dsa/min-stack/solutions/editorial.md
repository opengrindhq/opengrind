## Scan the stack when asked

A stack hands you its top at once. But the smallest value can sit anywhere in it, and any `pop` may take it away.

The simplest way is to keep the values in a list and look for the smallest only when `get_min` is called. `push`, `pop` and `top` touch the end of the list, so they are already fast.

The picture below runs one test, one call per step. Watch the shaded values: every `get_min` looks at the whole stack again.

<figure data-figure="scan"></figure>

It is correct, because it reads the stack as it is right now. But one `get_min` takes O(n) time on a stack of `n` values, and the question asks for O(1). The list takes O(n) space.

## Keep a stack of minimums beside the values

To answer at once, `get_min` needs the minimum worked out before it is called. The first idea is to save it in one variable, and lower it whenever a smaller value is pushed.

The picture below runs that idea on the same calls. Watch the saved number when 1 is popped.

<figure data-figure="one-minimum"></figure>

The variable was right until the smallest value left. Then we needed the minimum from before 1 arrived, and we had written over it.

So don't write over it. A pop leaves exactly the values that were there before the popped one was pushed. Their minimum was known then, so keep it.

That gives a second stack, `mins`, with one entry for each value:

- `push` compares the new value with the top of `mins` and puts the smaller one on `mins`. On an empty stack the value goes on as it is.
- `pop` takes the top off both stacks.
- `get_min` reads the top of `mins`.

The picture below runs it on the same calls. Watch `mins` when 1 is popped: the 2 it needs is already waiting underneath.

<figure data-figure="pairs"></figure>

### Why it's correct

Each entry of `mins` is the smallest value at or below its height. That holds when it is pushed: the entry below already covers every older value, so one comparison is enough. It keeps holding, because the values below can't change while this one sits on top of them. So the top of `mins` always covers the whole stack.

The trap is a repeated minimum. Suppose you save space by adding to `mins` only when a value is strictly smaller, and removing from it when a popped value equals its top. Push -1, -1 and 0, then pop twice. The second pop takes a -1 and removes the only entry for it, while the other -1 is still on the stack. With one entry for every value, each copy has its own.

### Cost

Every call does a fixed amount of work, so each is O(1) time. The second stack holds one entry for each value, so the space is O(n).
