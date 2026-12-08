## Try every value as the left end

The bottom of the best range is always one of the numbers in the input. So try each distinct value as the bottom. For each list, find the smallest number at or above that bottom with a binary search. The top of the range is the largest of those numbers. If some list has nothing at or above the bottom, skip that value. Keep the narrowest range, and on a tie keep the one with the smaller bottom.

This takes O(V * k * log n) time, where `V` is the number of distinct values, `k` the number of lists and `n` the longest list. With 3500 lists of 50 numbers, that is far too slow. It uses O(N) space for the sorted distinct values, where `N` is the total count of numbers.

## Min-heap with one pointer per list

Start with a pointer at the first number of each list. Put the numbers under the pointers into a min-heap, and track the largest of them. The range runs from the smallest pointer value (the heap's top) to the largest value seen.

Each step, record the range. Then move the pointer on the list that holds the smallest value. Only raising the bottom can narrow the range, and the bottom is the smallest pointer. Stop as soon as the list being moved has no more numbers, because no later range can use it.

On the first example, `nums = [[1, 4, 9], [2, 6], [5, 7, 8]]`:

| Pointers (values) | Smallest | Range | Width |
|---|---|---|---|
| 1, 2, 5 | 1 | [1, 5] | 4 |
| 4, 2, 5 | 2 | [2, 5] | 3 |
| 4, 6, 5 | 4 | [4, 6] | 2 |
| 9, 6, 5 | 5 | [5, 9] | 4 |
| 9, 6, 7 | 6 | [6, 9] | 3 |

The list holding 6 has no number after it, so the walk ends. The best range is [4, 6].

Each number is pushed and popped once, and each heap operation costs O(log k). The total is O(N log k) time for N numbers, with O(k) space for the heap.
