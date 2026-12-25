## Rebuild the running XOR for each element

Each value of `pref` mixes many hidden elements into one number. We have to get a single element back out.

The first one is easy. `pref[0]` holds only `arr[0]`, so they are equal. From there, work forward. At position `i` we already know every earlier element, so XOR them together into `running`. The missing element is the one that turns `running` into `pref[i]`.

To find it, use two facts about XOR. A value XORed with itself is 0, and a value XORed with 0 stays as it is. So if `running ^ element = pref[i]`, XORing both sides with `running` gives `element = pref[i] ^ running`.

The picture below runs this on the first example. Watch the blue cells grow, and compare the `running` column with the `pref[i]` column.

<figure data-figure="rebuild"></figure>

The answer is right, but every pass folds in all the found elements again. For 100,000 values that is about 5 billion XORs. The time is O(n²). The answer itself takes O(n) space, and nothing else grows.

## XOR each prefix with the one before it

Look at what `running` came to in each pass after the first. It was always the value of `pref` just before. That is what `pref[i - 1]` means: the XOR of every element before position `i`. We never had to work it out.

So two neighbouring prefixes are enough. The picture below lists the elements inside each one. Watch what the two rows share.

<figure data-figure="shared-part"></figure>

Every shared element appears twice, so it cancels to 0. Only the newest element is left: `arr[i] = pref[i] ^ pref[i - 1]`.

The next picture shows the same steps in binary. Going from one prefix to the next, a digit changes only where the new element has a one. So the digits that differ spell out the element.

<figure data-figure="in-binary"></figure>

### Why it's correct

`pref[i]` is `pref[i - 1] ^ arr[i]`, by definition. XORing with `pref[i - 1]` takes that part away and leaves `arr[i]`. This works at each position on its own, so there is only one possible answer.

### Two near misses

The first element has no prefix before it. If the loop starts at 0, Python reads `pref[-1]`, the last value. On `pref = [3, 5, 6]` that gives 5 for the first element instead of 3.

Subtracting is not the same as XOR. On `pref = [6, 3]`, `3 - 6` is -3, but the element is `3 ^ 6 = 5`. Subtraction undoes a running sum. Only XOR undoes XOR.

### Cost

Each element takes one XOR, so the time is O(n). The answer takes O(n) space, and the extra space is O(1).
