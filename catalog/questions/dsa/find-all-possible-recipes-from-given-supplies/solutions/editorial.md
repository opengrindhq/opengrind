## Sweep until nothing changes

Keep the set of items in hand, starting from the pantry. Walk through the recipes that are not yet made. Make any recipe whose items are all in hand, and add it to the set. Keep sweeping until one whole sweep makes nothing new.

One sweep is not enough, because a recipe can be listed before the dish it needs. Each extra sweep unlocks at least one more dish, so there are at most `n` sweeps, each checking up to `n` recipes with up to `k` items. That is O(n² · k) time in the worst case, and O(n + s) space for the set of items and the list of recipes. With at most 100 recipes and 100 items each, that is far too small to be a problem, so this is a good method to write first.

## Count missing items and queue the finished ones

For each recipe, count the items it lacks. This starts at the number of items it lists. Put the pantry items in a queue. Pop an item and lower the count of every recipe that needs it. When a count reaches zero, the recipe is made. Record it and add it to the queue, since other recipes may need it.

Walk through `cake and frosting`, with pantry `sugar, butter, cream`. The cake needs 2 items, and the frosting needs 2.

| Popped item | Recipes that need it | Their counts after | Made |
|---|---|---|---|
| sugar | cake | cake 1 | |
| butter | cake | cake 0 | cake |
| cream | frosting | frosting 1 | |
| cake | frosting | frosting 0 | frosting |

Each item is popped once and each listed item is looked at once, so the time is O(T + s), where T is the total number of listed items and s is the number of pantry items. The space is the same. The map of counts and the list of needs are both proportional to the input.

## Not enough

Checking only the pantry misses every dish built on another dish. A single pass in the given order misses any recipe listed before the dish it needs.
