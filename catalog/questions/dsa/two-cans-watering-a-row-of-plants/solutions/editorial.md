## Walk in from both ends

Nobody chooses a route here. Ann works from the left and Ben from the right, one plant at a time. The hard part is the plant in the middle of an odd row. Both of them reach it, and the wrong choice there can add a refill.

Start with the plants nobody shares. Ann's can only changes when Ann waters, and Ben's only when Ben does. So we keep the water left in each can, and ask one question at each plant: **does the can hold less than this plant needs?**

- If it does, count one refill and set the can back to full.
- Either way, take the plant's water out of the can.

It is tempting to add up what Ann's plants need and divide by the size of the can. That goes wrong because leftover water can't be saved up. A refill tops the can up to full, so the units still in it save nothing. On the needs 1, 6, 1, 6, 1, 6 with two cans of 6, dividing gives 3 refills, but the answer is 4.

Now the shared plant. **What matters there is the water left in each can, not the size of the can or who started where.** Compare the two amounts, and check only the fuller can.

The picture below runs this on a row of five plants. Before each watering, compare the can's bar with the plant's bar under it. At the end, look at who has more left.

<figure data-figure="walk"></figure>

Ben's can saved a refill at the last plant. Sometimes neither can has enough. The picture below shows that case on another row.

<figure data-figure="both-short"></figure>

Keeping one position at each end and moving both inward is called two pointers. Following the rules one plant at a time is called simulation.

### Why the count is right

Each round waters one plant from each end, so no plant is skipped or watered twice. The rules fix every refill: it happens exactly when a can is short. So following them gives the only possible count.

The loop runs while Ann is still to the left of Ben. In an even row they pass each other and nothing is left. In an odd row they stop on the same plant, which is handled once, after the loop.

At that plant, one refill is always enough, because a full can covers any plant. And if the fuller can is short, so is the other one.

### Two slips to avoid

Giving the shared plant to Ann every time looks harmless. Take plants `[2, 3, 4]`, with a can of 4 for Ann and 7 for Ben. Ann has 2 left and Ben has 3. Ben covers the middle plant, so the answer is 0, but Ann would refill and make it 1.

The other slip is refilling on an exact fit. A can with 5 units covers a plant that needs 5. Refill only when the can holds less.

### Cost

Each plant is visited once, with one comparison and one subtraction, so this is O(n) time. We store two positions, two amounts of water and the count, so it is O(1) space.
