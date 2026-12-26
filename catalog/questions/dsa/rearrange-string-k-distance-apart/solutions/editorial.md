## Place the letter with the most copies left

Any one letter is easy to place. The trouble comes at the end, when copies of a common letter are left and every open place is too close to the last one.

We could try every arrangement. But ten different letters already have over 3 million, and this string can hold 300,000 letters. We need a rule that picks the right letter at each place, once.

Here is a rule that sounds fair: take the first letter in the alphabet that is allowed. The picture below runs it on `aabbbcd` with `k = 3`. In each column, grey cells are letters that may not go there. Watch the pile of `b`.

<figure data-figure="early-letters"></figure>

The rule let `a` go ahead of `b` twice. So `b` started late, and its third copy ran out of room. The letter with the most copies left needs the most room, so it should go first whenever it is allowed. This is a greedy choice: it takes the best-looking letter now and never goes back.

The picture below runs that rule on the same letters. Watch `b` return as soon as its grey cells end.

<figure data-figure="most-left"></figure>

### In code

Two things must be quick: finding the allowed letter with the most copies left, and knowing when a letter is allowed again.

- **A max-heap** holds the allowed letters. It always hands over the largest item, here the letter with the most copies left.
- **A queue** holds the letters placed last, oldest first. When it holds `k` letters, the oldest has waited for `k - 1` others. It leaves the queue, and goes back into the heap if it has copies left.

When `k` is 0 or 1, nothing is ever too close, so return `s` itself.

### Why it never misses

Suppose some full arrangement matches ours so far, but puts `y` at this place where we put `x`. We chose `x`, so it has at least as many copies left as `y`. Reading on from here, the `x`s must catch up with the `y`s.

Swap the two names from this place on. Stop at an `x` where the counts are level and the next of the two letters, if any, is another `x`. Each letter still has the right number of copies, and no equal letters end up closer than `k`. The new arrangement matches ours one place further.

Repeat this at every place. So if any arrangement exists, our rule finishes one.

That also means that when our rule gets stuck, there is no answer. The picture below shows this on `aaabc` with `k = 3`.

<figure data-figure="stuck"></figure>

Three `a`s need places 0, 3 and 6 at the closest, and five letters only reach place 4. Return the empty string, not the part already built.

Two near misses break this:

- **Checking only the letter just before.** On `aaabc` with `k = 3`, that gives `abaca`, where the `a`s are 2 apart.
- **Refusing when a letter has more than `n / k` copies, rounded down.** On `aaabc` with `k = 2`, that limit is 2, so it refuses three `a`s. But `abaca` works.

### Cost

There are `n` places, and each takes at most one letter out of the heap and puts one back. The heap never holds more than 26 letters, so that is O(n log 26) time, which is O(n). The JavaScript version scans the 26 counts at each place instead, which is also O(n).

The counts, the heap and the queue each hold at most 26 entries. Beyond the answer itself, that is O(1) space.
