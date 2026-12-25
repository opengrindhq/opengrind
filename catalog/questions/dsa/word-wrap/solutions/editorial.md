## Fill the table from the last word

The words can't be reordered, so the only choice is where each line ends. The hard part is that a full line isn't always a good one. It can leave the next words with a big gap, and a big gap cubed is very expensive.

Still, most people first pack each line as full as they can. The picture below runs that on the fourth example, where a line is 6 wide. Watch the first line. It has no gap at all, and it costs us later.

<figure data-figure="fill-up"></figure>

The total is 126, but 66 is possible.

We could try every way to split the row instead. Each gap between two words either ends a line or doesn't. So `n` words have up to 2ⁿ⁻¹ splits, far too many for 300 words. Most of that work is repeated: many splits share the same break, and each one arranges the words after it again.

So ask only about the first line. It starts with the first word, and we choose which word it ends on. The words after it are the same question with fewer words. Their least cost doesn't depend on what the first line holds, so work it out once and keep it.

Let `best[start]` be the least cost for the words from `start` to the end. With no words left there is nothing to pay, so `best[n]` is 0. For each first line that fits:

`total = spare³ + best[end + 1]`

Here `end` is the line's last word, and `spare` is its unused space. Keep the smallest total in `best[start]`. Each box needs only boxes to its right, so fill them from the last word back. Building each answer from smaller answers already kept is called dynamic programming.

In the picture below, the blue words are on the line being tried. The orange words come after it, and the orange box holds their least cost. The arrow adds the line's own cost to that. Watch box 0, where the full line loses to a shorter one.

<figure data-figure="first-line"></figure>

### Why nothing is missed

Every arrangement has some first line, and we try each one that fits. The words after it should cost as little as possible, and their box already holds that.

We stop only when the line is too long, because adding words never makes it shorter. Stopping when the total fails to improve is a mistake. With `words = ["ab", "cd", "ef"]` and a width of 8, one word and two words on the first line both total 243. All three words fill the line exactly, and the answer is 0.

Count the spaces too. Every word but the line's first adds its letters plus one. With `words = ["aa", "bb", "cc"]` and a width of 5, forgetting that returns 28, but the answer is 27.

### Cost

Every word after the first takes at least two places, a space and a letter. So a line holds at most about half of `width` words, and each start tries no more lines than that. That is O(n × width) time. The boxes take O(n) space.
