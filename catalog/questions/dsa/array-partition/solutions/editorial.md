## Pair the two smallest, repeatedly

Look at the smallest value left. It must be paired with something, and in its pair it is the smaller value, so it adds itself to the total. Pair it with the next smallest value, add it, and repeat until nothing is left.

Finding the two smallest values takes a full scan each time, and there are `n` rounds, so this is O(n²) time and O(n) space. It is correct, but too slow for 20,000 values.

## Sort, then take every other value

Sort the array. In sorted order, pair up neighbours: positions 0 and 1, then 2 and 3, and so on. In each pair the smaller value is the one at the even position. So the answer is the sum of the values at positions 0, 2, 4, and so on.

Sorting takes O(n log n) time, and the sum is one more pass, so this is O(n log n) time and O(n) space for the sorted copy.

On the first example, `nums = [4, 1, 9, 4]`, sorted it is `1, 4, 4, 9`. The even positions hold 1 and 4, so the answer is 5. Pairing neighbours gives `(1, 4)` and `(4, 9)`, with smaller values 1 and 4.
