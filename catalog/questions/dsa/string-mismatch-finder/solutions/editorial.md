## Compare each index

Two long strings can look the same and still differ in one place. We need every such place, so a quick look is not enough.

One tempting shortcut is to ask which characters appear in both strings. That doesn't work, because the question is about where each character sits. `ab` and `ba` hold the same characters, yet they differ at both indices.

The strings have the same length. So index `i` in `s1` always has one partner: index `i` in `s2`. Whether that index belongs in the answer depends on those two characters and nothing else.

So walk both strings together. At each index, compare the two characters, and add the index to a list if they differ. The picture below does this for `planet` and `plants`. Watch the list: it grows only on orange.

This plain walk is also the brute force. It takes one comparison per index, which is O(n) time.

<figure data-figure="walk"></figure>

Don't stop at the first difference. The question asks for all of them, and this pair has two.

### When nothing differs

The list can end up empty. The question wants `[-1]` then, not an empty list. We only know this after the last index, so the check comes after the loop.

<figure data-figure="no-difference"></figure>

### Why it's correct

Every index is compared exactly once. It goes on the list when its two characters differ, and stays off when they match. So the list holds every index that differs and no other. We go from the first index to the last, so the list is already sorted.

### The trap: changing the strings first

It may seem tidy to make both strings lowercase before comparing. The picture below runs that version on `Hello` and `hello`.

<figure data-figure="ignore-case"></figure>

Lowercasing makes `H` and `h` the same character, so a real difference disappears. The smallest test that catches this is `case-trap`, with `a` and `A`.

Removing spaces is just as harmful. It shifts the characters after them to other indices, so the wrong pairs are compared. Leave both strings as they are.

### Cost

Each of the `n` indices takes one comparison, so this is O(n) time. For 100,000 characters, that is 100,000 comparisons.

No method can do fewer. Suppose a solution skips an index. The two characters there could match or differ, and the answer changes with them. So every index has to be read.

The list holds up to `n` indices when every pair differs, so it takes O(n) space. That list is the answer itself. Beyond it, we only keep the current index.
