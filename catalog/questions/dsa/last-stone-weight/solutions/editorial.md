## Re-sort each turn

Finding the two heaviest stones once is easy. The hard part is that the pile changes after every smash, and the next pair depends on the change.

The simplest way is to follow the rule and sort every turn. Sort the pile from heaviest to lightest and take the first two stones. If they differ, put the leftover weight back on the pile. Stop when at most one stone is left.

The picture below runs this on the fourth example, `stones = [4, 3, 10, 1, 3, 4]`. Watch the blue stone. It is the only new one in the next row.

<figure data-figure="sort-again"></figure>

This is correct, because it always finds the right pair. But look at how little each turn changes. Two stones leave, at most one comes back, and the rest are already in order. We sort them all again anyway.

Each turn removes at least one stone, so `n` stones need at most `n - 1` turns. A sort costs up to O(n log n), so the total is O(n² log n) time. The sorted copy takes O(n) space. With 30 stones that is fine. With a million it is not.

## Keep the heaviest on top

A turn asks only one question, twice: which stone is the heaviest now? It never asks how the other stones are ordered.

So we don't need a sorted pile. We need a pile that hands over its heaviest stone and takes in a new one, both cheaply. That is a **max-heap**, also called a priority queue. Its heaviest item is always on top, at the front of the list.

1. Put every stone in the heap.
2. Take the top stone, then take the new top. These are the two heaviest.
3. If their weights differ, push the difference back.
4. Repeat while the heap has at least two stones.

In the picture below, orange is the pair being smashed and blue is the leftover. Watch where the leftover lands. The 6 goes straight to the front, but the 2 doesn't, because a 3 is heavier.

<figure data-figure="heaviest-on-top"></figure>

### Why it's correct

The rule already says which stones to smash, so there is no choice to get wrong. We only have to find the right pair every time. The first stone out is the heaviest, and the next one out is the heaviest of the rest. The leftover goes back in before the next turn, so the heap always holds exactly the stones that are left.

If several stones share a weight, it doesn't matter which one comes out. Equal stones leave the same pile behind.

### Where it goes wrong

- **Losing the leftover.** On `stones = [3, 9]`, throwing both stones away returns 0. The 9 should go back as a 6.
- **Smashing the lightest pair.** On `stones = [2, 3, 10]`, the 2 and the 3 leave a 1, and then the 10 ends as a 9. Smashing the heaviest first gives 7, then 5, and 5 is the answer.
- **Reading an empty heap.** On `stones = [5, 5]` nothing is left, so check for that and return 0.
- **Using a min-heap.** Java's `PriorityQueue` puts the smallest on top, so give it the reverse order. Python has max-heap functions such as `heappop_max` from version 3.14. In an older version, store each weight as a negative.

### Cost

There are at most `n - 1` turns. Each one takes two stones out and puts at most one back, and each of those costs O(log n). Filling the heap costs no more than O(n log n). So the time is O(n log n), and the heap takes O(n) space.
