## Shoot the soonest each minute

For each monster, work out the first whole minute at which it has reached the city. Keep a list of the monsters still alive. At each shot, find the one that arrives soonest and check whether it arrives later than the current minute. If it does not, the game is lost, and the count so far is the answer. Otherwise remove that monster and move on to the next minute.

This is correct, because every shot goes to the most urgent monster. But finding the soonest monster means scanning the whole list each time. With 100,000 monsters that is about 5 billion steps in the worst case, so the work is O(n^2) time, with O(n) space.

## Sort the arrival minutes

Compute each monster's arrival minute and sort the list. Then the shots line up with the sorted list: shot number `k` (counting from 0) lands at minute `k` and must land before the arrival at index `k` of the sorted list, so the check is `arrival > k`. The first arrival that is not later than its shot ends the game, and the count of shots before it is the answer. If every arrival passes its check, all `n` monsters can be destroyed.

Walk through example one: `dist = [5,2,9]` and `speed = [1,2,3]`. The arrival minutes are `5`, `1` and `3`. Sorted, they are `1, 3, 5`. Shot 0 is at minute 0, and `1 > 0`. Shot 1 is at minute 1, and `3 > 1`. Shot 2 is at minute 2, and `5 > 2`. All three are destroyed, so the answer is `3`.

Sorting costs O(n log n) time, and the scan is linear. The method is O(n log n) time and O(n) space.
