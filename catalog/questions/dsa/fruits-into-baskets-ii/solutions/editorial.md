## List every basket that could work

The rule tells us exactly what to do, so there is no clever choice to find. The hard part is following it closely. A basket can fail in two ways: it is already taken, or it is too small.

So we keep a mark for each basket, saying whether it is taken. For each fruit type, check every basket and list the ones that are unmarked and big enough. We build the list from left to right, so its first entry is the leftmost basket that works. Take that one and mark it. If the list is empty, the fruit type is unplaced.

The picture below walks the fourth example, one fruit type at a time. The blue band is the quantity to place: a basket has room when its column reaches the top of the band. The grid has a cell for every check, and each step fills a whole row.

<figure data-figure="every-option"></figure>

This is correct, because it follows the rule word for word. With `n` fruit types and `n` baskets it always makes n × n checks, 16 here. That is O(n²) time, and the marks and the list take O(n) space.

Look at the list, though. Only its first entry is ever used, so the checks after it are wasted.

## Scan the baskets for each fruit

The first basket that works, counting from the left, is the leftmost one. Nothing further right can change that, so the scan can stop there and no list is needed.

For each fruit type, go through the baskets from the left:

- If the basket is taken, pass over it.
- If it is too small, pass over it too. It stays free for a later fruit type.
- Otherwise take it, mark it and stop.

If the scan passes over every basket, count the fruit type as unplaced.

The picture below runs this on the same example, one check per step. Watch the reason each basket is passed over: the 8 would fit in the basket of 9, but the 4 already has it. The blank cells at the end are the checks we never made: 10 checks do the work of 16.

<figure data-figure="scan"></figure>

Following a rule step by step like this is called simulation. Taking the first place with enough room is known as first fit.

### Why it's correct

When the scan stops, every basket to the left was taken or too small. So the one it stopped at is the leftmost that works, which is what the rule asks for. A taken basket is never emptied, so its mark never has to be undone.

One near-miss looks only at the first free basket and gives up if it is too small. With `fruits = [5, 2]` and `baskets = [3, 6]`, it never gets past the 3 for the fruit type of 5. It returns 1, but the 5 fits in the 6 and the 2 fits in the 3, so the answer is 0.

Another gives each fruit type the smallest basket with room. That wastes less space, but it isn't the rule. With `fruits = [3, 6]` and `baskets = [6, 5]`, the 3 must take the 6, and the fruit type of 6 is left over. The answer is 1, not 0.

### Cost

In the worst case nothing fits, and every fruit type still checks every basket. So the time is O(n²), the same as before, but the scan often stops early. With at most 100 of each, that is at most 10,000 checks. The marks take O(n) space.
