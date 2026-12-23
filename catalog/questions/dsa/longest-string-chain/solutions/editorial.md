## Test every pair of words

A chain can start at any word and go many ways from there. Growing one chain and hoping it is the longest doesn't work. In the fourth example, starting from `on` gives `on`, `ion`, `lion`. That misses the chain through `i` and `in`.

So look at the end of a chain instead. The word just before `ion` must be one of its parents. If we know the longest chain that ends at each parent, we follow the longest of those and add `ion`.

A parent is always one letter shorter. So sort the words by length, and every parent has its number before a longer word needs it. For each word, find its parents by testing every word in the list.

The picture below runs this. Each step fills one row of the grid, then one number in the row of boxes under it.

<figure data-figure="every-pair"></figure>

It is correct, but watch how few cells turn green. A list of 1,000 words has a million cells. For `n` words of up to `L` letters, that is up to O(n² · L²) time: a pair can need `L` deletions, each building a word of about `L` letters. The words and their numbers take O(n · L) space.

## Delete one letter and look up the shorter word

A word's parents don't have to be searched for. Each one is the word itself with one letter deleted, so a word of 4 letters has at most 4 possible parents. Make those words, and look each one up.

The lookup uses a hash table: a store that finds a word's entry in one go, however many words it holds. It maps each word to the longest chain that ends there.

The picture below runs this on the same words. Watch the lower row: the words left after each deletion turn green when they are in the table.

<figure data-figure="remove-letter"></figure>

At `ion`, two of the three deletions are in the table. `on` ends a chain of 1 and `in` ends a chain of 2, so `ion` gets 3.

### Why it's correct

Every word before the end of a chain is a parent of the next. Deleting each letter in turn finds every possible parent, so none is missed. All shorter words are already in the table, so each number read is final. And every chain ends at some word, so the largest number is the answer.

Working out each answer from smaller answers already stored is called dynamic programming.

### Two near misses

- **Trying only the last letter.** On `["b", "cb", "bcd"]`, the parent of `cb` is `b`, found by deleting the first letter. Trying only the last letter gives 1, but the answer is 2.
- **Comparing only neighbours in the sorted list.** On `["a", "cd", "ab", "abc"]`, `cd` sits between `a` and `ab`. The chain `a`, `ab`, `abc` still has 3 words, and comparing neighbours finds only 2.

A repeated word needs no special care. Both copies have the same parents, so they get the same number.

### Cost

Sorting takes O(n log n) comparisons of lengths. Each word then makes at most `L` deletions, and each builds and looks up a word of about `L` letters. That is O(n · L²) time, plus the sort. With `L` at most 16, a word needs at most 16 lookups instead of a test against all 1,000 words.

The table holds up to `n` words, which is O(n · L) space. The deletions of one word add O(L²).
