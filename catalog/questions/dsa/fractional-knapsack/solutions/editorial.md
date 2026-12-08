## Pick the best item again and again

Each time, look over the items not yet used and find the one with the most value per unit of weight. Take as much of it as fits. Then repeat with what is left, until the knapsack is full or every item has been looked at.

Taking the best item first is always right, but scanning for it on every step costs O(n) each time, so the whole run is O(n^2) time, with O(n) space for the list of unused items. It is correct and fine for small inputs, but slow for 100,000 items.

## Sort by value per unit of weight

Sort the items by value per unit of weight, highest first. Walk the list. Take each item whole while it fits. When the next item doesn't fit, take the part that does and stop, since the knapsack is then full.

The first example, `values = [40, 90, 30]`, `weights = [4, 15, 6]`, `capacity = 10`, has ratios 10, 6 and 5 per unit. The first item fits whole: 40, and 6 units are left. The second item gives 6 units of its 15 at 6 per unit: 36. The total is 76, and the third item is never needed.

Sorting takes O(n log n) time and O(n) space.
