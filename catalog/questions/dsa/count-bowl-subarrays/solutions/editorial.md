## Check every pair of ends

A bowl can be three walls long or as long as the whole row. One wall can also be an end of many bowls. From one wall alone, we can't tell where its bowls stop.

The simplest way is to try every pair of ends. Both ends must be taller than every wall between them. So we only need the tallest wall between them. As the right end moves one step, one more wall joins the inside, and a single comparison updates the tallest.

The picture below does this on the first example. Its grid has a cell for every pair of ends.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 100,000 walls make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow.

Look at the two green cells again. In the first bowl the tallest wall inside is 2. In the second it is 5. Could two bowls ever share the same one?

## Nearest taller walls with a stack

Take one wall, and suppose it is the tallest wall inside a bowl. Where can the ends be?

- An end must be taller than our wall. So it can't be closer than the nearest taller wall on that side.
- It can't be past that nearest taller wall either. Then a taller wall would be inside, and ours would not be the tallest.

**So each wall is the tallest inside at most one bowl, the one between its nearest taller walls.** Every bowl has exactly one tallest wall inside, because the numbers are distinct. A wall with a taller one on both sides does get a bowl, since nothing between those two is taller than it. So count those walls.

The picture below takes each wall in turn. Watch which walls have a taller one on both sides.

<figure data-figure="one-per-wall"></figure>

### Finding the nearest taller walls

Now we need the nearest taller walls, without a search from every wall. Go left to right, and keep the walls that haven't met a taller one yet. A new wall ends the wait of every shorter one.

The waiting walls always get shorter from oldest to newest. A taller newcomer would have removed the shorter ones before it. So the new wall only checks the newest waiting wall, then the next, and stops at the first taller one.

We add and remove at the newest end only, so the waiting walls are a stack. Because it always runs from tall to short, it is called a monotonic stack.

It gives both sides:

- **On the right:** a wall comes off when its first taller wall arrives.
- **On the left:** once the shorter walls are off, the wall left on top is the new wall's nearest taller one.

Watch the two rows below fill in. They are the rows the last picture took as known.

<figure data-figure="waiting-walls"></figure>

### Why nothing is missed

A wall that came off early can't be the nearest taller wall of a later one. The wall that removed it is taller and closer. So the top of the stack is always the right choice.

Two slips break this:

- **Comparing only with the walls next door.** On the first example, 5 stands right next to 2, which is shorter. Its taller wall on the left is 7, one step further. This slip returns 1, and the answer is 2.
- **Counting every wall that comes off.** On `[1, 2, 3, 4, 5, 6]`, five walls come off the stack, but none has a taller wall on its left. The answer is 0.

### Cost

The loop inside a loop looks slow. But each wall goes on the stack once and comes off at most once, so the whole run takes O(n) time. The two rows and the stack hold at most `n` positions each, so it is O(n) space.
