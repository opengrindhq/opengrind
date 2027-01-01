## Compare each card with all five

Five cards can match in many ways, and some hands look alike. Two pairs and three of a kind both have only three different ranks. So what should we measure?

Start with the suits. A Flush is the best hand, and it needs one suit on all five cards. If there is only one different suit, we are done.

Otherwise only the ranks matter. Three of a Kind needs three cards that share a rank, and a Pair needs two. So we look for the largest group of cards with one rank.

The simplest way is to take each card and read all five ranks, counting the ones that match. The picture below does this on the first example. Blue cards match the card at the arrow.

<figure data-figure="compare-every-card"></figure>

The answer is right, because every group is counted in full. But the group of three 5s is counted three times, once from each of its cards.

Five cards take 25 comparisons, and a hand is always five cards. So this is O(1) time and O(1) space. The waste would show in a longer hand: `n` cards would take `n × n` comparisons.

## Check the suits, then count the ranks

Each rank needs only one count. So read the cards once, and let each card add one to the count of its own rank.

The suits still come first. Keep each different suit once. If only one is left at the end, the hand is a Flush. The picture below checks the second example.

<figure data-figure="one-suit"></figure>

If there is a second suit, count the ranks. Store the counts in a hash map, which finds the count for a rank in one lookup. Along the way, remember the largest count.

The next picture returns to the first example and lays the cards out in one row for each rank. Watch the longest row: it reaches three on the third card, and the last two cards don't change it.

<figure data-figure="count-ranks"></figure>

Counting how often each value appears like this is called frequency counting.

### Why the largest count is enough

Each rank hand asks whether some rank has at least a certain number of cards. If any rank has that many, the most common rank does too. So we compare the largest count with 3 first, then with 2.

Use "3 or more", not "exactly 3". The hand `[13, 13, 13, 13, 2]` has a count of 4, and it is still Three of a Kind.

Counting the different ranks is not enough. The hand below has three different ranks, as the first example does, but its answer is Pair.

<figure data-figure="two-small-groups"></figure>

A Flush can't hide a better rank hand, since it is the best of the four. It can't even contain a pair: two cards with the same rank and suit would be the same card.

### Cost

We read five suits and five ranks, once each. That is O(1) time. We keep at most five counts and four different suits, so the space is O(1) too. For `n` cards, the time would be O(n) on average.
