## Sum the first stretch, then count up past the list

Read the stretch that starts at the first number. Keep adding while each number is exactly one more than the one before it, and stop at the first break. Call the total `T`. The first number alone is always a stretch, so `T` is at least `nums[0]`.

The answer is the smallest number at or above `T` that is not in the list. Put the list's values in a lookup set, so each membership check is quick. Start at `T` and count upward while the set holds the number. The first number the set lacks is the answer.

Walk through `[4, 5, 1, 9]`. The stretch is `4, 5`, since `1` is not `6`. Its sum is `9`. The set holds `4, 5, 1, 9`, so `9` is taken. `10` is not in the set, so the answer is `10`.

Building the set and reading the stretch are each one pass over the list. The count-up can take at most as many steps as the list has values, because each step passes a value the list holds. The whole method is O(n) time and O(n) space.
