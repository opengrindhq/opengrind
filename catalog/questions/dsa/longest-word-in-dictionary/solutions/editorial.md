## Check every prefix against the list

It isn't enough for a word to be long. Every prefix of it must be in the list too, and those can sit anywhere: before the word, after it, or nowhere.

The simplest way is to follow the rule as written. For each word, write out its prefixes and search the list for each one. If they are all there, the word is buildable. Keep the longest buildable word, and on a tie keep the alphabetically first.

The picture below runs this on the fourth example. Watch the lower row: it holds the prefixes that each word has to search for.

<figure data-figure="every-prefix"></figure>

It is correct, but it repeats itself. `cat` and `car` both search for `c` and `ca`. Then `ca` comes along and searches for `c` again.

For `n` words of up to `L` letters, there are up to `n · L` prefixes. Each search reads up to `n` words and compares up to `L` letters. That is O(n² · L²) time. The prefixes of one word take O(L²) space.

## Sort, then look up one shorter word

Suppose we already know that `ca` is buildable. Then `c` is in the list, and so is `ca`. Those are all the prefixes of `car`, so `car` is buildable with nothing more to check.

So one question settles a word: is the word without its last letter buildable? For that, the shorter word must be decided first.

Sorting alphabetically takes care of the order. A prefix always comes before the words that extend it, as `car` comes before `cart` in a printed dictionary.

Now go through the sorted words once. Keep the buildable ones in a hash set, a store that says whether it holds a word without reading through the others. A word goes in if it has one letter, or if the set holds the word without its last letter.

The picture below runs this on the same words. Watch the single box in the lower row. However long the word is, that one shorter word is all it looks up.

<figure data-figure="walk"></figure>

Look at the last step. `to` is in the list, but it never got into the set, because `t` is missing. So `top` fails on one lookup.

### Why it's correct

Every word in the set has all its prefixes in the list. A one-letter word has none to find. A longer word goes in only when its shorter word is already there, with all of that word's own prefixes. No buildable word is missed, because its shorter word is also buildable and was decided earlier.

The tie needs no extra code. Among words of one length, the sorted order reaches the alphabetically first one first. So `best` changes only for a strictly longer word.

### Two near misses

- **Looking for the shorter word in the list instead of the set.** On `["ab", "abc"]`, `abc` finds `ab` in the list. But `ab` itself needs `a`, which is missing. That mistake returns `abc`, and the answer is an empty string.
- **Sorting by length alone.** Shorter words still come first, so the lookups work. But words of one length keep the order they were given in. The fourth example then returns `cat` instead of `car`.

### Cost

Sorting takes O(n log n) comparisons of up to `L` letters each, so O(n log n · L) time. The walk makes one lookup for each word, which adds O(n · L). The sorted list and the set take O(n · L) space.
