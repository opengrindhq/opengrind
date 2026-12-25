## Count the letters that appear an odd number of times

There are far too many ways to split the letters into `k` groups to try them all. But we only need a yes or a no. So ask two smaller questions: what is the fewest palindromes these letters can make, and what is the most?

Start with the fewest. In a palindrome, every letter away from the middle has an equal partner in the mirrored place. Only the middle needs no partner. The picture below shows this on `banana`. Watch what happens to `b`.

<figure data-figure="partners"></figure>

A letter that appears an odd number of times always leaves one copy without a partner. That copy needs a middle, and each palindrome has only one. So `s` needs at least as many palindromes as it has such letters. If there are none, it still needs one.

Finding them takes one pass. Keep a set of the letters still waiting for a partner. If the next letter is already in the set, the two pair off and it leaves. If not, it joins. The picture below runs this on `banana` with `k = 1`.

<figure data-figure="pair-off"></figure>

The letters left in the set are the ones with an odd count. Here they are `b` and `a`, so one palindrome is too few.

Now the most. Every palindrome needs a letter, so there can't be more palindromes than letters. The picture below starts from the fewest and takes pairs apart until every letter stands alone.

<figure data-figure="every-k"></figure>

So the answer is true exactly when `fewest <= k <= most`. Here `fewest` is the size of the set, and `most` is the length of `s`.

### Why every k between works

We can always reach the fewest: give each letter without a partner its own palindrome, and put all the pairs around one of them. If every letter has a partner, one palindrome holds all the pairs.

From there, taking a pair out as its own palindrome adds one. Splitting that pair into two single letters adds one more. The count climbs by one each time until it reaches the length, so it never jumps over a `k`.

An empty set gives `fewest = 0`, though one palindrome is still needed. That does no harm, because `k` is never below 1.

### Mistakes that look right

- **Leaving out the upper bound.** In `abcabc` every letter has a partner, so 0 is at most 7 and the check passes. But six letters can't make seven palindromes.
- **Asking for exactly the fewest.** `aabbc` has one letter without a partner. It still makes two palindromes, such as `aabb` arranged as `abba`, and `c`.
- **Counting only the letters that appear once.** In `banana` that finds just `b`. The letter `a` appears three times, and its third copy has no partner either.

### Cost

Each letter is read once and does constant work, so this is O(n) time. The set never holds more than 26 letters, so it is O(1) space.

The C++, Java and JavaScript versions keep 26 true-or-false flags in place of the set, and count the flags that are on. A flag flips each time its letter is read.
