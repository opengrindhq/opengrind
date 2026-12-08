## Shift each element into place

Keep the front of the array sorted. At the start, the first element alone is sorted. Take the next element, the key, and compare it with the sorted values just before it, moving from right to left. Every value bigger than the key moves one place right. When a value that is not bigger is found, or the start of the array is reached, drop the key into the gap that opened up. The front is now one element longer, and it is still sorted.

Repeat this for every element. Each element moves only past the sorted values bigger than it, so the work for one element is the number of places it has to travel.

Walking through example 2, `arr = [10, 3, 7]`:

- Key 3. The 10 is bigger, so it shifts right. The 3 goes to the front: `[3, 10, 7]`.
- Key 7. The 10 is bigger, so it shifts right. The 3 is not bigger, so the 7 goes after it: `[3, 7, 10]`.

Complexity: in the worst case, a reversed array, every element travels to the front, so the time is O(n^2). On a sorted array each element is compared once and stays put, so the time is O(n). The sort uses only a few variables, so the extra space is O(1).
