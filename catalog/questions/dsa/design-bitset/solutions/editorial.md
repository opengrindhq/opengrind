## Keep the bits and scan them on every call

`fix` and `unfix` touch one bit. `flip` changes all of them at once, and `count` asks about all of them at once. Those are the hard calls.

The plainest way is to keep the bits in a list and do what each call says. A flip rewrites every bit. `count`, `all` and `one` add up the whole list. `to_string` joins it.

The picture below walks the fourth example, one call at a time. Watch how often a call has to visit the whole row.

<figure data-figure="rewrite-all"></figure>

It is correct, because the list always holds the real bits. But a flip, a count, an `all` or a `one` each cost O(size). With 100,000 bits and 100,000 calls, that is up to 10 billion steps, which is too slow. The space is O(size).

Only `to_string` has to visit every bit, because its answer is that long. It is called at most five times, so we can leave it alone.

## Keep a flip flag and a running count of ones

Start with the flip. After it, every bit is the opposite of what it was. So the old row still tells us everything, as long as we remember to read it the other way round.

That means a flip needs no writing in the row. Keep one extra value, `inverted`. When it is 0, a stored bit is the real bit. When it is 1, the real bit is the opposite of the stored one. A flip only switches `inverted`.

The counting calls get the same treatment. Keep the number of real ones in `ones`, and correct it on every change:

- **A fix that turns a 0 into a 1** adds one. **An unfix that turns a 1 into a 0** takes one away.
- **A flip** turns the zeros into ones, so `ones` becomes `size - ones`.

The picture below runs the same calls. The stored row is on top, and its opposite is drawn under it. Watch the blue tint, which marks the real bits. A flip moves it to the other row and leaves every stored bit alone.

<figure data-figure="two-readings"></figure>

Putting work off by writing down that it is owed is called a lazy update. Here it is a lazy flip, and `inverted` is the flip flag.

### Why the answers stay right

The real bit at `idx` is always `bits[idx] ^ inverted`. The sign `^` is XOR: it gives 1 when its two sides differ, so XOR with 1 swaps a bit. A flip switches `inverted`, which swaps every real bit at once.

A write has to go through the same rule. To make a real bit read as `value`, store `value ^ inverted`. After a flip, `fix` stores a 0.

`ones` changes only when a real bit changes. So first compare the real bit with the wanted value, and do nothing if they match. The picture below leaves that check out, on a test that fixes the same bit twice.

<figure data-figure="counted-twice"></figure>

### Cost

`fix`, `unfix`, `flip`, `all`, `one` and `count` each touch a fixed number of values, so each is O(1) time. `to_string` visits every bit, so it is O(size). The row takes O(size) space, and `inverted` and `ones` are two numbers more.
