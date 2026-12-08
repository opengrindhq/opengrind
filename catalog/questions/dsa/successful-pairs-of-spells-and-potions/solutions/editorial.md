## Check every pair

For each spell, multiply it by each potion, and count the products that reach `success`. This is simple and correct. But with 100,000 spells and 100,000 potions there are 10 billion pairs to check. Time is O(n·m). The extra space is O(1).

## Sort the potions and search for the first success

Look at one spell. A potion works when `spell × potion ≥ success`. So once the potions are in order from weakest to strongest, the ones that work always form a block at the end of the list. Find where that block starts, and the count is the number of potions from there to the end.

Sort the potions once. For each spell, run a binary search over the sorted list. Each step checks the product at the middle potion. If it reaches the target, the start of the block is at or before that point, so search left. Otherwise search right. Compare products, not quotients, so no rounding is needed.

On the first example, `spells = [2, 6]` and `potions = [3, 1, 4, 1]`, with `success = 6`. Sorted, the potions are `[1, 1, 3, 4]`.

- Spell 2 needs a potion of at least 3. The first such potion is at index 2, so the count is `4 - 2 = 2`.
- Spell 6 needs a potion of at least 1. That is index 0, so the count is `4 - 0 = 4`.

The result is `[2, 4]`. Sorting takes O(m log m), and each of the n searches takes O(log m), so the total time is O((n + m) log m). The sorted copy takes O(m) space.
