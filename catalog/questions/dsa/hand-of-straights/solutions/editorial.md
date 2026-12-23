## Sweep the values from smallest up

A card in the middle of the hand could be the first, second or last card of a group. The hard part is knowing which.

The plain way is to try every choice. Put a card in one group, see if the rest works out, and take it back if it doesn't. The choices multiply with every card, so a hand of a few dozen cards can already take far too long.

Look for a card that has no choice. The smallest number in the hand is one. Nothing lower is there to come before it, so it can only be the first card of a group. If three cards show that number, three groups must start there.

Each of those groups then needs one card of every next number, up to the group size. So whole groups come off the hand with nothing to decide. Now some other number is the smallest one left, and the same reasoning applies again.

Doing the one safe thing at each step and never taking it back is called a greedy algorithm. In code:

1. Count the cards of each number.
2. Walk the numbers from smallest to largest. Say `groups_here` cards of a number are left. Start that many groups there.
3. Take `groups_here` cards from that number and from each of the next `group_size - 1` numbers. If any has fewer left, return `False`.

The picture below runs this on the fourth example. Watch the green block: it is as tall as the number of groups that start, and as wide as one group.

<figure data-figure="sweep"></figure>

The code also checks first that the group size divides the length of the hand. If it doesn't, some cards must be left over, and no sweep is needed.

### Why the answer is right

If the sweep reaches the end, every card sits in a group, so the split exists. If a number runs short, the groups that need it were all forced. Any other split would have to start those same groups, so there isn't one.

The picture below shows a hand that fails this way. Watch the block at 3 ask for more cards of 4 than there are.

<figure data-figure="runs-short"></figure>

Checking only that some card of 4 is left would miss this. Two cards are there, but three groups need one each.

### The trap: a set instead of counts

It is tempting to keep the numbers in a set and cross them off. A set holds each number once, so a second card with the same number is lost. The picture below runs that idea on `[1, 2, 2, 3, 3, 4]`, which does split into 1, 2, 3 and 2, 3, 4.

<figure data-figure="lost-copy"></figure>

### Cost

Say the hand has `n` cards. Counting them with a hash map takes O(n). Sorting the different numbers takes O(n log n) at most. The sweep visits each number once, and no card is taken twice, so the sweep is O(n). Together that is O(n log n) time. The counts hold at most `n` numbers, which is O(n) space.
