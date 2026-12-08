You get a list of whole numbers. Its length is a power of 2.

Shrink the list in rounds until one number is left. Each round cuts the list into neighbouring pairs: the first two numbers, then the next two, and so on. The round builds a new list half as long. Pair number `i`, counting from 0, leaves behind its smaller number when `i` is even, and its larger number when `i` is odd. The new list replaces the old one, and the next round starts from it.

Return the single number that is left at the end. A list that starts with one number is already finished.

## Constraints

- `1 <= nums.length <= 1024`
- `nums.length` is a power of 2
- `1 <= nums[i] <= 10^9`
