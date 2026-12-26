## Push each number: it stays or is popped

You can't skip a number of the stream. Even one the target doesn't want must be pushed before the next can be read. So for each number there is one choice: does it stay, or is it popped?

The direct way is to build a real stack. Push a number, then search the whole target for it, and pop it if it isn't there. After that, compare the stack with the target to see whether to stop. With 100 numbers and 100 target values, the searches and comparisons can take thousands of steps. In general it is O(n × m) time for `m` target values.

But the stream and the target only go up. So we don't need to search: the only value that can match is the next one the target wants. And we don't need to compare: the stack always holds exactly the target values we have already met.

One pointer into the target replaces both. Call it `want`: it marks the value wanted next. For each number:

- Push it.
- If it equals `target[want]`, it stays, and the pointer moves on.
- Otherwise, pop it at once.

Stop after the last target value. The picture below runs this on the first example. Watch the blue values of the target: they are the stack. Notice that 5 is never read.

<figure data-figure="walk"></figure>

### Why it is correct

Suppose the stack is right so far, and we push a number that isn't wanted next. The stream only goes up, and the target skipped this number, so the target never wants it later. If it stayed, the next target value would land on top of it. So it must be popped, and before anything else is pushed.

A wanted number must stay, because a popped number can't be read again. So every move is forced, and the list we return is the only one.

### Knowing when to stop

The stack equals the target the moment the last target value is pushed. Any move after that is one too many.

The picture below runs the version that reads the whole stream, on `target = [2, 5]` with `n = 7`. Its stack ends up right, so the slip is easy to miss. The list of moves is what's wrong.

<figure data-figure="read-on"></figure>

When the last target value is `n`, both versions return the same moves. Test with a stream that goes on past the target.

### Cost

The loop runs once for each number up to the last target value, and that is at most `n`. Each pass does constant work, so this is O(n) time. The list of moves has at most two entries for each number, so it takes O(n) space. Beyond that list, we store only `want` and the current number. With `n` at most 100, the direct way is fast enough too. What we gain is mostly shorter code.
