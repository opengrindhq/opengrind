## Check each word in place

The palindrome check is short. The care goes into deciding what is a word, since gaps can be wide and can sit at either end of the string.

The simplest way splits `s` into words, builds the reverse of each word and compares the two. It is correct, and it reads each character only a few times, so it takes O(n) time. But the list of words and their reverses can each be as long as the string. That is O(n) extra space.

We don't need those copies. Reading a word backwards puts its last letter first. So a palindrome's first letter must equal its last, its second must equal the second from the end, and so on. **Each letter has one partner, and both already sit in the string.**

Put `left` on the first letter of a word and `right` on the last. Compare them in lower case. If they match, move both one place inward. If they differ, stop, because no later pair can repair it. Moving two positions toward each other like this is called two pointers.

The picture below checks every word of `level noon kayak run`. Watch how each word finishes: with a middle letter, with no letter left over, or at the first pair that differs.

<figure data-figure="pairs"></figure>

### Finding the words

Now walk along the string with `i`. On whitespace, move on by one. On a letter, a word starts: keep that position in `start`, then move `i` until it reaches whitespace or the end of the string. The word runs from `start` to `i - 1`.

A wide gap is just several steps that count nothing. The picture below shows this on `x  Aa   b`, where two of the words have only one letter.

<figure data-figure="gaps"></figure>

### Why it is correct

The walk starts a word only on a letter and ends it only at whitespace or the end of the string. So it finds every word once, and never an empty one.

Inside a word, `left` and `right` are always equally far from the two ends, so they stand on partners. When they meet or pass each other, every pair has been compared. One pair that differs rules the word out. If none does, the word equals its reverse.

### Traps

- **Splitting at every single space.** Two spaces in a row leave an empty piece between them. It equals its own reverse, so it gets counted. The picture below shows it on the test `double-space-trap`.

<figure data-figure="empty-piece"></figure>

- **Comparing exact letters.** In `AbBa`, the first letter is a capital and the last is small. They must still match, as the test `case-trap` checks.
- **Leaving out one-letter words.** One letter has no pair, so nothing can differ, and it counts. The test `single-letters` has five of them.

### Cost

The walk reads each character once or twice, and the pair check reads each letter at most once more. So the time is O(n), the same as building the reverses. What we save is memory: a few positions and a count take O(1) extra space.
