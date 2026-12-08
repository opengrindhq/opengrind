## Try each start until the totals stay high enough

Start at one. Walk the list, adding each number to the running total. If the total drops below one at any point, the start is too small, so try the next start. The first start that never fails is the answer.

The answer can be as large as about ten thousand, and the list has at most a hundred numbers, so this stops after roughly a million additions at most. That is fine for these limits, but it does more work than it needs to: O(n × answer) time, O(1) space.

## Track the lowest running total

Every running total is the start plus the sum of the numbers so far. Whatever the start is, the lowest running total decides everything: the start has to lift that lowest point up to one.

So walk the list once. Keep the running total of the numbers, and keep the lowest value that total has reached, beginning at zero. The lowest value starts at zero so that a list which never dips still gets a start of one. The answer is one minus the lowest value.

Take `[2, -5, 1, 3]`. The running totals are `2`, `-3`, `-2` and `1`. The lowest is `-3`, so the answer is `1 - (-3) = 4`. Starting at 4 gives totals `6`, `1`, `2` and `5`, and all of them are at least 1.

This takes O(n) time and O(1) extra space, because each number is added once and only two values are kept.
