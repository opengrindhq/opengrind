## Copy every value into a list

`peek` must show the next value and leave it there. But the iterator we are given can only move forward. To see a value we must call its `next`, and that takes the value out for good.

So the first idea, letting `peek` call the iterator's `next`, goes wrong at once. The picture below runs it on the values 4 and 7.

<figure data-figure="value-lost"></figure>

A value we have read must be kept somewhere. The simplest way is to keep them all. The constructor reads the whole iterator into a list called `values`. A number called `pos` holds the place of the next value to return.

A list can be read at any place, as often as we like. So `peek` reads the value at `pos`, and `next` reads it and adds 1 to `pos`. `has_next` checks that `pos` is less than the length.

<figure data-figure="copy-all"></figure>

This is correct, and every call takes O(1) time. The cost is in the constructor. It reads all `n` values before anyone asks for one, so it takes O(n) time and O(n) space. An iterator that never ends could not be wrapped at all.

## Keep one value read ahead

Look at which values `peek` ever needs. It only shows the very next one. The values after it can stay in the iterator until their turn comes.

So keep just one value that has been read but not returned yet. Call it `ahead`. The constructor reads the first value into it.

- `peek` returns `ahead` and reads nothing.
- `next` returns `ahead`, then reads the following value into its place. If the iterator has nothing left, `ahead` becomes empty.
- `has_next` says whether `ahead` holds a value.

The picture below runs the same calls. Watch the orange value. It has left the iterator, and it waits in `ahead` until `next` returns it.

<figure data-figure="keep-one"></figure>

### Why it's correct

After every call, `ahead` holds the first value not returned yet, and the iterator holds the ones after it. `peek` changes neither. `next` returns `ahead` and refills it, so the same is true again. When `ahead` is empty, the iterator is empty too, and nothing is left.

The easy mistake is in `has_next`. It is tempting to ask the iterator. But once the last value is in `ahead`, the iterator is empty while one value is still waiting. The picture below shows it on a single value.

<figure data-figure="asks-iterator"></figure>

An empty `ahead` also needs a mark that no real value can equal. The Python, Java and JavaScript code uses `None` or `null`. A C++ `int` has no such value, so that code keeps a separate flag, `has`.

### Cost

Each call reads at most one value from the iterator, so it takes O(1) time. The constructor also reads just one. The class stores one value and the iterator it was given, so it adds O(1) space.
