## Scan from each start

Two equal cards can sit anywhere, and one value may be on many cards. The shortest run is the one between the two equal cards that lie closest together.

The simplest way is to try every starting card. Walk right, and remember the values seen on the way. The first value that repeats ends the walk, since going on only makes the run longer.

The picture below does this on the fourth example, `cards = [1, 5, 8, 5, 1, 1]`. The grid beside the cards has a cell for every run, holding its number of cards. Each step walks along one row and stops at the first repeat.

<figure data-figure="each-start"></figure>

It is correct, because each start finds the shortest run that begins there. But the walks read the same cards again and again. When 100,000 cards are all different, every walk goes to the end, which is about 5 billion reads. That is O(n²) time. The set of seen values takes O(n) space.

## Remember the last position

Turn the question round. Instead of asking where a run from this card ends, ask where a run ending at this card should start.

It must start at an earlier card with the same value, or this card adds nothing. There may be several. The picture below stands on the last card, a 1, and looks back at the other two.

<figure data-figure="nearest-copy"></figure>

The nearest copy always gives the shortest run ending here. So each value needs only one thing remembered: the position where it was last seen.

Walk the cards once. At each position `j`:

1. Look up where this value was last seen.
2. If it was seen at `last`, the run holds `j - last + 1` cards. Keep it if it is the shortest so far.
3. Write down `j` as the value's last position, over any older one.

The picture below runs this on the same cards. Each step settles one whole column of the grid, every run that ends at that card. Watch the note for value 1: it moves from 0 to 4, and that is why the last card finds a run of only 2.

<figure data-figure="last-copy"></figure>

Notes that find a position by its value like this are called a hash map.

### Why nothing is missed

Take the shortest run. Its two ends are equal cards, or we could drop an end and make it shorter. No other copy lies between them, for the same reason. So when the walk reaches the right end, the map holds exactly the left end, and that run is measured.

Two near-misses break this:

- **Keeping the first position instead of the last.** On `cards = [4, 8, 4, 8, 8]`, the last two 8s are neighbours. Notes that still hold the first 8 measure 4 cards there, and the result is 3 instead of 2.
- **Forgetting the plus one.** On `cards = [9, 9]`, the positions are 1 apart, but the run holds 2 cards.

### Cost

Each card takes one lookup and one write. Both take constant time on average, so this is O(n) time. The map can hold every value in the list, so it is O(n) space.
