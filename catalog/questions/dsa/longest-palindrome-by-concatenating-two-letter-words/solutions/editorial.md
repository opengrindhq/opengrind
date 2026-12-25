## Count the words, then pair them

You choose the words and their order, so there are far too many strings to try. Look at what a finished palindrome asks for instead.

The picture below shows one, joined from five words of the fourth example. Match its letters from the two ends inward.

<figure data-figure="mirrored-ends"></figure>

So each word at the front needs its reverse at the back. For `rt` that is `tr`. For `oo` it is another `oo`, because `oo` reads the same both ways. Every such pair adds four letters.

Only a middle word has no partner. It must mirror itself, and there is one middle. So a palindrome is pairs, plus at most one word like `oo` standing alone for two more letters.

### Finding the partners

The simplest way is to search the list for each word's reverse and remove both. A search may read the whole list, so that is O(n²) time. For 100,000 words it can mean billions of comparisons.

Where a word stands in the list doesn't matter. Only the number of copies does. So count them first, in a hash map from each word to its copies. Then one lookup answers how many partners a word has.

Give each different word one turn:

- **It is its own reverse.** Two copies make a pair. An odd count leaves one spare, which could stand in the middle.
- **It isn't.** It makes as many pairs with its reverse as the smaller of the two counts.

The picture below runs this. Watch the palindrome fill from both ends, and see what happens to the second spare.

<figure data-figure="pair-up"></figure>

Both `rt` and `tr` get a turn, but their pairs must be added once. The code adds them only when `word < reverse`, at the word that comes first in the alphabet.

### Why nothing longer exists

A word has only one possible partner: its reverse. So using a pair never takes a word that some other pair needs, and we can make every pair there is. After that, no two words left over can mirror each other. The middle is the only place left, and it holds one word.

### Mistakes that look right

- **Never filling the middle.** For `["aa", "aa", "bb"]` that gives 4. The `bb` can go between the two `aa`, so the answer is 6.
- **Adding 2 for every spare.** `["aa", "aa", "aa", "bb", "bb", "bb", "cc"]` has three spares. That gives 14, but only one fits, so the answer is 10.
- **Adding the same pairs at both words.** `["lm", "ml"]` then gives 8, twice the real length.

### Cost

Counting looks at each word once, and there is one turn for each different word. That is O(n) time. There are only 26 × 26 = 676 different two-letter words, so the map never grows past that size: O(1) extra space.
