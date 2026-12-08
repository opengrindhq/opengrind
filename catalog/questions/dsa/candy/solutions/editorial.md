## Sweep until nothing changes

Give everyone one candy. Then walk the row from left to right. If a child rates higher than a neighbor and holds no more candy than that neighbor, give the child one more than that neighbor. Repeat full walks until one walk changes nothing.

Every change is forced, so when the walks stop, the counts are the smallest that work. The catch is speed. One walk carries a fix only one step along a falling run, so a long run of falling ratings needs about as many walks as it has children. The time is O(n²) in the worst case, which is too slow for 2 × 10^4 children.

## Two passes, keep the larger

Start with one candy each. Make a pass from left to right: a child who rates higher than its left neighbor gets one more than that neighbor. Make a second pass from right to left, doing the same for the right neighbor. Each child now has two counts, one from each side. Keep the larger of the two, and add the counts up.

The rule is a constraint with two sides, and each pass takes care of one side. Keeping the larger count keeps both sides satisfied. Each child is visited a fixed number of times, so the time is O(n) and the extra space is O(n).

Walk through `[4, 6, 4, 5]`, the first example. The left pass gives 1, 2, 1, 2, since the 6 beats the 4 before it and the 5 beats the 4 before it. The right pass gives 1, 2, 1, 1, since only the 6 beats the 4 after it. Keeping the larger of each pair gives 1, 2, 1, 2, a total of 6.
