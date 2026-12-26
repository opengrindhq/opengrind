## Try every subarray

One change can join the rising values on its two sides, but only when the new value fits between its neighbours. That last condition is easy to miss.

The simplest way is to try everything. Take each subarray, and try each of its positions as the changed one. Two things must hold:

- The values you keep must already be strictly increasing.
- If the changed value has a neighbour on both sides, an integer must fit strictly between them. So the neighbours must be at least 2 apart.

The picture below does this on `[1, 2, 2, 3]`. Watch the three tries where the kept values rise, but there is still no room.

<figure data-figure="every-try"></figure>

It is correct, because a subarray is skipped only when it is no longer than the best so far. Every other one is tried at each position until one works. But there are about n²/2 subarrays, each with up to n positions to try. Each try reads up to n values. That is O(n⁴) time and O(1) space, hopeless for 100,000 values.

## Join two runs around one changed value

The slow way reads the same values again for every try. Call a stretch where each value is above the one before it a **run**. Once we choose the changed position, only two runs touch it: the one just before it and the one just after it. The picture below shows when they can join.

<figure data-figure="room"></figure>

So two lengths per position are enough:

- `up_to[i]` is how long the run is that ends at `i`.
- `from_here[i]` is how long the run is that starts at `i`.

One pass from the left fills the first list, and one from the right fills the second. Lists filled this way are called prefix and suffix arrays. The picture below fills both for `[1, 3, 2, 4, 5]`.

<figure data-figure="runs"></figure>

Now change each position in turn and read the two lengths beside it. The next picture does this. Watch the brace, which says how far apart the neighbours are.

<figure data-figure="walk"></figure>

### Why nothing is missed

A fixable subarray either needs no change or has one changed position. With no change, it lies inside one run, so `best` starts at the longest run. With a change at `i`, its kept values lie in the two runs beside `i`. If there is room, both runs count in full. If not, only one side can, so we take the longer one.

At the two ends of a subarray there is always room, because the new value may be any integer, even a negative one. That is why any two neighbouring values are fixable.

### Two near misses

It is tempting to ask only that the right neighbour is above the left one. On `[1, 2, 2, 3]` that returns 4, but no integer lies between 2 and 3. The answer is 3.

It is also tempting to slide a window that holds at most one place where the values fail to rise. In `[1, 3, 2, 4, 5]` there is one such place, from 3 to 2, so the window returns 5. But changing the 3 or the 2 leaves neighbours only 1 apart. The answer is 4.

### Cost

Three passes do a fixed amount of work at each position, so this is O(n) time. The two lists of lengths take O(n) space.
