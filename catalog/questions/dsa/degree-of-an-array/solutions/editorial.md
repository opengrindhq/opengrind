# Degree of an Array

The top count of a list is the most times any one value appears in it. We need the shortest run of neighbouring entries that keeps the top count of the whole list. A run that keeps the top count must contain every copy of some value that reaches the top count, so the shortest such run for a value goes from its first copy to its last copy.

## Rescan the list for each value

Count each value by scanning the list. Then, for each value that reaches the top count, find its first and last positions by scanning again. The length of its run is last minus first plus one. Keep the smallest. Each scan costs O(n), and the work repeats for every distinct value, so the time is O(n * d), where d is the number of distinct values. The space is O(d).

## Record first, last and count in one pass

Walk the list once. For each value, record the position where it first appears, the position where it last appears, and how many times it appears. The walk is O(n). Then look only at the values with the top count, and take the smallest last-minus-first-plus-one among them. That step is O(d). The total time is O(n) and the space is O(n).

## Walkthrough

Take the list [4, 1, 4, 1, 4, 2, 3]. The value 4 appears three times, at positions 0, 2 and 4. The value 1 appears twice, so it does not reach the top count of 3. The value 4 has the top count, and its first position is 0 and its last is 4. The run is 4 - 0 + 1 = 5, which is the answer.
