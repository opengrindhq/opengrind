## Walk forward from the first element

Each value of `encoded` mixes two elements of the hidden array into one number. On its own, `encoded[1] = 5` could come from 1 and 4, from 0 and 5, or from many other pairs. We have to find the one pair that is really there.

One element is given: `arr[0]` is `first`. So we could guess `arr[1]`: try 0, 1, 2 and so on, until `arr[0] ^ guess` equals `encoded[0]`. Then guess `arr[2]` the same way. An element can be as large as 131,071. With 9,999 elements to find, that can take over a billion guesses.

We don't have to guess. Two facts about XOR give the element directly:

- A value XORed with itself is 0.
- A value XORed with 0 stays as it is.

So if `previous ^ element = x`, XOR both sides with `previous`. The two copies of `previous` cancel, and `element = previous ^ x`. One XOR replaces up to 131,072 guesses.

The picture below writes each value of `encoded` as one fact about two neighbours. Watch how filling in one row leaves only one empty cell in the next.

<figure data-figure="unlock"></figure>

The next picture shows why one XOR is enough, digit by digit. A one in the encoded value means the two neighbours differ in that column. A zero means they match.

<figure data-figure="in-binary"></figure>

### Why it's correct

`arr[0]` is given, so it is right. If `arr[i]` is right, then `arr[i] ^ encoded[i]` is the only value that fits as `arr[i + 1]`. So each right element gives the next one, all the way to the end. Nothing is left to choose, so there is exactly one answer.

An encoded value of 0 needs no special case. It means the two neighbours are equal, and XOR with 0 copies the element.

### Two near misses

The first is to XOR every encoded value with `first`. The picture below runs that mistake on the first example. The element after `first` comes out right, which hides the bug.

<figure data-figure="always-first"></figure>

It needs at least two encoded values to fail. On `encoded = [2, 3]` with `first = 1`, it returns `[1, 3, 2]` instead of `[1, 3, 0]`.

The second is to put `first` in the answer, but start XORing from 0. On `encoded = [4, 7]` with `first = 3`, that returns `[3, 4, 3]` instead of `[3, 7, 0]`. Every element after the first is missing one XOR with 3. When `first` is 0 nothing is missing, so the bug hides there.

### Cost

There is one XOR for each value of `encoded`, so the time is O(n). The answer takes O(n) space, and the extra space is O(1).
