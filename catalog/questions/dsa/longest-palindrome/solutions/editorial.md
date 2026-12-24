## Sort the letters and count each run

You may put the letters in any order, so there are far too many strings to try. Look at what a finished palindrome asks for instead.

The picture below shows one built from the letters of `success`. Each letter needs an equal letter in the mirrored place. Only the middle place has no partner.

<figure data-figure="partners"></figure>

So a palindrome is a set of pairs, plus at most one single letter in the middle. Which pairs we can make depends on how many copies of each letter we have, not on their order in `s`.

The simplest way to see the copies is to sort the letters. Equal letters then sit side by side in one run. A run with an even count is all pairs. A run with an odd count is pairs with one letter spare.

The picture below walks the sorted letters, one run at a time. Watch the spares: the first one turns green and takes the middle, and every later one is crossed out.

<figure data-figure="groups"></figure>

### Why nothing longer exists

Every pair is used, because one copy can go on each side. Two spares are never the same letter, so they can't partner each other. Only one of them fits, in the middle, and it doesn't matter which. No other letter could be added.

### Cost

Sorting takes O(n log n) time, and the walk after it takes O(n). The sorted copy of the letters takes O(n) space.

## Count each letter in a table

Sorting does more work than we need. We never use the order of the runs, only their sizes. A table of counts, also called a hash map, gives the same sizes in one pass.

<figure data-figure="tally"></figure>

Now split each count in two. The spare is `count % 2`, which is 1 for an odd count and 0 for an even one. The rest, `count - spare`, goes in pairs. The picture below does this for each letter. Watch which spare turns green.

<figure data-figure="pairs-and-spares"></figure>

The code adds up the letters in pairs and remembers whether it saw any spare. If it did, it adds 1 at the end, once.

### Mistakes that look right

- **Adding 1 for every odd count.** `Zzzzzzzz` is one capital and seven small letters. Both counts are odd, so this gives 8. Only one spare fits in the middle, so the answer is 7.
- **Leaving out odd counts, or keeping only the longest one whole.** In `pppqqqr`, `p` and `q` each still give a pair. The first mistake gives 1 and the second gives 3. The answer is 5.
- **Never filling the middle.** The same `pppqqqr` then gives 4, one short.

### Cost

Counting looks at each letter once, so it is O(n) time. There are at most 52 different letters, so the table never grows past that size: O(1) extra space.
