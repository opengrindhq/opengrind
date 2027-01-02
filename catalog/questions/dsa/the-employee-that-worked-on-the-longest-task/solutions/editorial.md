## Keep the best task so far

Employee 3 closes the log of `example-1`, at time 9. That task is still the shortest of the three. It only began at 7, when employee 0 finished.

So every length is a subtraction: the time a task finished, minus the time the task before it finished. For the first task we subtract 0, because the clock starts there.

With that, one plan is to fill a list with all the lengths. A second walk finds the largest of them. A third picks the smallest id among the tasks that have it. For L entries this takes O(L) time and O(L) space.

Three walks are still fast, so there is no time to win back. The waste is the list. In `example-1` the lengths are 4, 3 and 2, and after the 4 nobody needs the other two.

**Once a task has lost to another, it can never be the answer: the one that beat it is always ahead.** One task is therefore enough to remember, the best so far. Dropping the list brings the space down to O(1).

When a new task is measured, its length decides first:

- a longer task takes over;
- a shorter task is out;
- with equal lengths, the smaller id wins.

The finish time must be remembered too, since the next task is measured from it. That holds even when the task itself is out.

Step through the second example below. Only one task after the first changes the box.

<figure data-figure="scan"></figure>

The best length begins at -1, below any real length. That is how the first task gets into the box without a rule of its own.

Ties are rarer, so they get a picture to themselves.

<figure data-figure="tie"></figure>

There the smaller id came second. In `tie-two-tasks` it comes first, and the later task is simply out.

### Why it is correct

Suppose the box is right for the tasks read up to now. The next task can only change the answer by beating the one in the box, and that is the one comparison we make. So the box is right again. It is right after one task, so it stays right to the end of the log.

### Four ways to get it wrong

**Forgetting the first task.** A loop that compares neighbours naturally starts at the second entry. The first task then has no length at all. Here is what that costs on `first-task-longest`.

<figure data-figure="first-skipped"></figure>

**Keeping the first of a tie.** Testing only for "longer" looks complete until two lengths match. `tie-trap` then gives 1, and the right answer is 0.

**Letting a smaller id win on its own.** The id check needs "equal length" beside it. Without it, employee 0 wins `example-1` with a task of 3, although employee 2 worked for 4.

**Saving the finish time only when a task takes over.** In `example-1` the second task is out, but it still ran until 7. A version that keeps the old time, 4, measures the last task as 9 − 4 = 5. It then returns 3 instead of 2.

### Cost

The loop does a fixed amount of work per entry, so it takes O(L) time. No entry can be left unread, because any of them may be the longest task. The space is O(1): the last finish time, and the best task's employee and length.
