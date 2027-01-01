## Build the backward list

The question is about a list we don't have yet: `nums` read from its last value to its first. So the plain way is to write that list out, then look at it.

Copy the values into a new list, `backwards`, starting from the end of `nums`. Then walk it and compare each value with the one before. If a value is smaller, the order is broken and the answer is `false`.

The picture below checks the first example. The step from 4 to 4 is level, and that is allowed.

<figure data-figure="write-it-out"></figure>

It is correct, because it does exactly what the question asks. Copying and checking each take one pass, so the time is O(n). The new list holds every value again, so the space is O(n). For 100,000 values, that is a second list of 100,000 values, made only to be looked at once.

## Check each neighbouring pair

The second list holds nothing new. Two neighbours in `nums` are still neighbours when we read backwards. They only change places.

**So a drop in `nums` is a climb backwards, and a climb in `nums` is a drop backwards.** The backward list must never drop. That means `nums` must never climb.

The picture below walks the first example. Follow the blue and orange values: orange is on the right in `nums`, and comes first in the row below.

<figure data-figure="no-climb"></figure>

The fourth example climbs once, at its very end. Watch what that climb becomes in the lower row.

<figure data-figure="one-climb"></figure>

In code, compare `left = nums[i]` with `right = nums[i + 1]`. If `left < right`, return `false` straight away. If the walk ends with no climb, return `true`.

### Why it's correct

Every step of the backward list is one pair of `nums`, turned round. The walk checks every pair, so it checks every step of the backward list. Stopping at the first climb is safe, because no later pair can repair it.

A list with one value has no pairs. The loop never runs, and the answer is `true`.

### Two traps

It is tempting to compare only the first value with the last. On `[4, 9, 1, 2]` the ends look fine, since 4 is above 2. But 4 climbs to 9 inside the list, so the answer is `false`.

The other trap is `<=` in place of `<`. Then a level step counts as a climb, and `[3, 3, 3, 3]` gets `false`. Read backwards it is still four equal values, which are in order, so the answer is `true`.

### Cost

There are `n - 1` pairs, and each is compared once, so the time is O(n). Only the position and the two values are kept, so the space is O(1).
