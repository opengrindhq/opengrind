## Check every number in the range

Go through each number from `lower` to `upper`. A number that is not in the list is missing. Join each run of missing numbers into one range. Each range ends where the next present number begins, or at `upper`.

This is correct. But the range can hold about 2 billion numbers, so it is far too slow when the bounds are wide. Time is O(upper - lower + n), space is O(n) for the set of present numbers.

## Walk the list and emit each gap

Keep `want`, the next number you expect to see. It starts at `lower`. Each number in the list either matches `want` or is bigger. If it is bigger, the stretch from `want` up to one below it is missing, so emit it. Then set `want` to one more than the number. After the list ends, if `want` is still at most `upper`, emit the stretch from `want` up to `upper`.

Each number in the list is visited once, and no missing number is ever visited on its own. Time is O(n), and the only extra memory is the output.

Walkthrough with example 1: `nums` is `[0, 1, 3, 50, 75]` and the range is 0 to 99. `want` starts at 0. The numbers 0 and 1 match it, so `want` becomes 2. The number 3 is bigger than 2, so 2 is emitted as `[2, 2]`, and `want` becomes 4. The number 50 gives `[4, 49]`, and `want` becomes 51. The number 75 gives `[51, 74]`, and `want` becomes 76. Nothing is left in the list, and 76 is at most 99, so `[76, 99]` is emitted. The answer is `[[2, 2], [4, 49], [51, 74], [76, 99]]`.
