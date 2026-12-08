## Sort by position in arr2

Give each value in arr2 its position as a rank. Every other value gets a rank after the last position. Then sort arr1 by rank, breaking ties by value, so the leftover values come out in ascending order.

Each copy of a value gets the same rank, so the copies stay together. The sort does the whole job: a value in arr2 lands in its slot, and a leftover value lands after all of them, in order.

On the first example, `arr1 = [5, 1, 4, 4, 9, 0, 5, 2]` and `arr2 = [4, 5, 0]`, the ranks are 4 to 0, 5 to 1, 0 to 2, and every other value to 3. Sorting by those ranks puts the 4s, then the 5s, then the 0, then 1, 2 and 9.

Sorting costs O(n log n) time and O(n) space. With at most 1000 values that is fast enough, so this is a sound answer in an interview.

## Count and write out

Values are at most 1000, so there are few possible values to count. Count how many copies of each value arr1 holds. Then walk arr2 in order and write out each value as many times as it was counted. Clear its count so it is not written again. Finally walk the values from 0 to 1000 and write out whatever counts remain.

On the same example, the counts are 0 once, 1 once, 2 once, 4 twice, 5 twice and 9 once. Walking arr2 writes 4, 4, then 5, 5, then 0. The final walk writes 1, 2 and 9. The answer is `[4, 4, 5, 5, 0, 1, 2, 9]`.

Time is O(n + 1001), which is O(n) because the value range is fixed. Space is one table of 1001 counts, so it is constant.
