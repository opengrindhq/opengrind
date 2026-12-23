## Try every first pick

The hard part is that no item is a safe first pick. The item worth the most for its weight can leave a gap that nothing fills.

The picture below runs that tempting plan. The items weigh 2 and 3, and are worth 10 and 16. The bag holds 7 units.

<figure data-figure="gap"></figure>

So we try every item that fits as the first pick. After one pick, the same question remains for a smaller bag. The total is this item's value plus the most the room left can hold. We keep the largest total, and a bag that fits nothing is worth 0.

Step through the picture. Each step puts one item in the purple room and adds it to what the blue room can hold. Watch for the two orange boxes. Both ask what 2 units can hold, and the second is worked out from scratch.

<figure data-figure="tries"></figure>

This is correct, because every packing starts with some item, and we try them all. But the same rooms are solved again and again. With `n` item types and lightest weight `w`, that is up to O(n^(capacity / w)) time. The call stack takes O(capacity / w) space.

## Best value for each capacity

The most that 2 units can hold doesn't depend on how we came to have 2 units left. So work it out once and keep it. There are only `capacity + 1` sizes of bag, and each needs only smaller ones.

Keep a row of boxes, where `best[room]` is the most value a bag of that size can hold. Fill it from 0 upward. For each size, ask which item went in last. Look back by its weight, and add its value to that box.

Step through the picture. Each step fills one purple box, with an arrow from one item's weight back, for each item that fits. Watch box 4. It reads box 2, which already holds a weight-2 item, and puts in another.

<figure data-figure="order"></figure>

Filling a table from smaller answers like this is called dynamic programming. This one is the unbounded knapsack: "unbounded" because copies never run out.

### Why nothing is missed

Take the best packing for some size, and lift out any one item. What remains must be the best packing for the room left. If a better one existed, swapping it in would beat the packing we started with. We try every item as the one lifted out, so the best packing is always among them.

Each box starts from the box before it, because a bigger bag can hold anything a smaller one can. That is why a bag with a gap still counts.

The usual slip is to use each item once, by walking the rooms from high to low for each item. Box 4 then reads box 2 before the item has gone into it. With values 4 and 9, weights 3 and 7, and capacity 9, that returns 9. Three copies of the first item give 12.

### Cost

Each of the `capacity` sizes tries all `n` items once. That is O(n · capacity) time. The boxes take O(capacity) space. At the limits, that is 500,000 looks back.
