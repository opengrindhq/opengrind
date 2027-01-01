## Cut one copy at a time

The letters of `s` are mixed up, and the target may use a letter more than once. So looking for the target inside `s` won't work. We have to share out single letters.

Start the way you would with scissors:

1. Look for the first letter of the target in the pile and take it out. Do the same for its second letter, and so on.
2. If the whole target is spelled, count one copy and start again with the letters left.
3. If a letter is missing, stop. The copies made so far are the answer.

The picture below runs this on the fourth example, where the letters `okbxobok` must spell `book`. Watch the second copy: it finds a `b` and an `o`, but there is no second `o`.

<figure data-figure="cut"></figure>

It is correct, because every copy uses exactly the same letters. It doesn't matter which `o` a copy takes, so no other way of sharing them does better. Once a letter is missing, no later copy can be made either.

The searching is the slow part. Each letter of each copy may look along the whole pile. At most `n` searches succeed, because each one takes a letter out for good, and the first search that fails ends it all. That is O(n²) time, where `n` is the length of `s`. The pile is a copy of `s`, so it takes O(n) space.

## Count the letters, then take the smallest ratio

One `o` is as good as another. So we never need to know where a letter is, only how many there are.

First, read `s` once and keep a count for each letter. Call these counts the supply. The picture below does this on the same example.

<figure data-figure="tally"></figure>

Count the target the same way. Its counts are the need: how many of each letter one copy uses.

Now take one letter of the target at a time. If a copy needs one `b` and `s` has two, then `b` is enough for two copies. If a copy needs two `o`, divide the supply by two and round down.

Every copy needs all of its letters, so the letter that runs out first decides. The answer is the smallest of these results. Any other letter in `s` gets a count too, but nothing asks for it.

Watch `o` in the next picture. It has the biggest supply, 3, and it is still enough for only one copy.

<figure data-figure="limits"></figure>

This is a frequency count: how many there are of each kind of item. The Python and JavaScript code keep it in a hash map, from letter to count. The other two use a list of 26 numbers.

### Why it is correct

No answer can be higher than the smallest result, because that letter would run out. And that many copies can always be made, because every letter has enough for them. So the smallest result is exactly the answer.

### The traps

- **Charging a doubled letter once.** With `s = "aaaaa"` and `target = "aa"`, this says 5. Each copy uses two `a`, so the answer is 2.
- **Skipping a letter that `s` doesn't have.** Its supply is 0, so it is enough for 0 copies. With `s = "hello"` and `target = "world"`, looking only at the letters they share says 1. The answer is 0.

### Cost

We read `s` once and `target` once, with constant work for each letter. Then there is at most one division for each of the 26 letters. That is O(n + m) time, where `m` is the length of `target`. There are at most 26 counts for each string, so the extra space is O(1).
