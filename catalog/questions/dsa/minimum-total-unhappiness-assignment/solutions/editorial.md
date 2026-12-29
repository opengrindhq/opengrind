## Trade slots between neighbours

Several guests can want the same slot, and only one of them gets it. So one guest's choice changes what is left for everyone else.

Trying every assignment would work, but 10 guests already have over 3 million of them, and `n` can be 1000.

A tempting shortcut is to let each guest in turn take the nearest free slot, the lower one on a tie. The picture below tries it on the fourth example. Watch slot 1.

<figure data-figure="nearest"></figure>

A guest with value 2 took slot 1, and the guest who wanted it had to go to slot 3. An early guest never knows who comes later. Taking the higher slot on a tie doesn't help: on `[2, 2, 3]` the guest with value 3 then ends up at slot 1.

So start from any assignment, and improve it. Take two neighbouring slots where the higher guest comes first, and let those two trade. Each of them moves by exactly one slot, so each gap changes by exactly 1.

The picture below starts with the guests in the order given. Count the orange cells: they are the total.

<figure data-figure="trades"></figure>

The total went from 10 to 2, and no trade ever raised it. That is no accident. The higher guest moves one slot later. That hurts only if they want the earlier slot or one before it. The lower guest moves one slot earlier. That hurts only if they want the later slot or one after it. For both to be true, the lower guest would have to want a later slot than the higher one. So **at most one of the two loses**, and the other's gain covers it.

### Cost

The code sweeps over the slots again and again, so it takes O(n²) time. The copy of the list takes O(n) space. That is fine for 1000 guests, but slow for a million.

## Sort and match in order

Look at where the trades stopped: the guests stood in order, from lowest to highest. They stop there from any start, because any other line has a higher guest just before a lower one. So **we can skip the trades and build that line directly**.

Sort the values. The lowest guest gets slot 1, the next gets slot 2, and so on. Then add up the gaps. The picture below does this for the same five guests.

<figure data-figure="in-order"></figure>

### Why it's correct

Take any best assignment. If a higher guest sits just before a lower one, trade them: the total doesn't go up. Keep going until no such pair is left. That is the sorted line, so its total is as small as the best. Turning a best answer into ours without losing anything is called an **exchange argument**.

Guests with equal values can stand in either order. Their gaps add up to the same total.

### The traps

**Keeping the order given.** On `[2, 1, 4, 3]` that gives a total of 4, but the answer is 0. Two trades fix it.

**Counting slots from 0.** Slots start at 1, but list positions start at 0. On the values 1 to 8 in order, matching values to positions gives 8 instead of 0.

**Dropping repeated values.** Two guests with value 1 still need two slots. On `[1, 1]` a set of values leaves one guest and a total of 0, but the answer is 1.

### Cost

Sorting takes O(n log n) time, and adding up the gaps takes O(n). So the total is O(n log n) time. The sorted copy takes O(n) space and leaves the caller's list as it was.
