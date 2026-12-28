## Wait one day at a time

The order is fixed, so the only choice is when to take a break. The hard part is counting breaks: one break can serve several types at once.

The plainest way is to live through the calendar. For each type, note the day it is ready to run again. Then try one day at a time. If the next task's type is still resting, today is a break. Otherwise the task runs.

The picture below does this for `tasks = [20, 30, 30, 20, 30]` with `space = 3`. Each row is a task and each column is a day.

<figure data-figure="day-by-day"></figure>

It is correct, because a day is a break only when the rule forces one. But it does work for every break. With 100,000 tasks of one type and a `space` of 100,000, the answer is 10 billion days. This takes O(answer) time, and O(k) space for the `k` different types.

## Jump to the earliest day

Look at a wait in that picture. We already know the day it will end, so there is no need to visit the days before it.

A task has only two limits:

- It comes after the task before it, so it can't run before the next free day.
- Its type must be ready, on `last + space + 1`, where `last` is the last day that type ran.

It runs on the later of those two days. So we keep the last day each type ran in a hash map, which finds a type's day in one lookup.

The picture below places one task per step. Watch the cells to the left of each green one: every one is grey or orange, so the task could not have run sooner.

<figure data-figure="jump"></figure>

Five tasks take five steps, where the calendar took ten. The first wait skips days 3, 4 and 5 in one jump. The second `20` then needs no break of its own. Its rest ended on day 4, during the break taken for `30`.

### Why running early is safe

Could it pay to hold a task back? No. Running a task earlier makes the next free day come earlier. It also makes that task's type ready earlier. Neither can delay a later task. So every task runs on the first day any plan could give it, and the last task does too.

### Two near misses

**Counting the gap in tasks.** It is tempting to measure the gap between two tasks by their positions in the list. Then each repeat adds its missing breaks. On `tasks = [1, 2, 1, 2]` with `space = 2`, that adds one break for the second `1` and one for the second `2`, giving 6. But one break serves both, and the answer is 5. Store days, not positions.

**Leaving out the 1.** With `last + space`, only `space - 1` days pass between two tasks. On `tasks = [2, 2]` with `space = 1`, that returns 2 in place of 3.

### Cost

Each task takes one lookup, one comparison and one write, so this is O(n) time. The map holds one entry for each type, which is O(k) space. The answer can pass 32 bits, so the day needs a 64-bit integer in C++ and Java.
