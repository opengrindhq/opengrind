## Give the earliest processor the longest tasks

A processor's finish time mixes two things we don't control: when it becomes free, and how long its longest task is. We only choose which tasks go together, and where.

The simplest way is to try every way to deal out the tasks, four to each processor. Two processors have 70 ways, three have 34,650, and four have over 63 million. With 25,000 processors that is hopeless.

### Only the longest of the four counts

All four tasks start together, each on its own core. So the processor is done when its longest task is done. The other three cost nothing extra.

The picture below fills the earlier processor in two ways. Watch where the orange bars end.

<figure data-figure="four-cores"></figure>

So the places beside a long task should go to the next longest tasks. They are free there. Anywhere else, one of them might be the longest of its four.

That fixes the groups: the four longest tasks together, then the next four, and so on.

### Which processor takes which group

Suppose the group with the longer tasks sits on the processor that is free later. Trade the two groups. The picture below does this at free times 4 and 10.

<figure data-figure="trade"></figure>

Before the trade, the last finish was a late start plus a long task. Afterwards, no processor has both.

So the earliest processor takes the longest group, the next takes the next group, and so on. The code sorts the processors by free time and the tasks from longest to shortest. Processor `i` takes the four tasks from position `4 * i`, and the one at `4 * i` is its longest.

The picture below runs this on the third example. Watch the orange tasks: they get shorter as the processors start later.

<figure data-figure="hand-out"></figure>

### Why it's correct

Take any best plan. Two kinds of trade turn it into ours, and neither makes the last finish later.

- **Tasks:** put a longer task beside an even longer one, and send the shorter task back. The processor with the even longer task finishes when it did before. The other one can't finish later, because it got a shorter task.
- **Groups:** move the longer group to the earlier processor. Say its longest task is `L`, and it was on the processor free at `late`, which finished at `late + L`. After the trade both processors finish by then: one runs `L` from an earlier start, and the other runs shorter tasks from `late`.

This is an **exchange argument**. Since we always take the best-looking choice and never go back, the method is called **greedy**.

### The traps

**Handing out the shortest tasks first.** It looks tidy to sort both lists the same way. The picture below shows who is left with the long task.

<figure data-figure="shortest-first"></figure>

**Spreading out the long tasks.** Giving each processor one of the longest tasks feels fair. On the first example it puts the 7 on the processor free at 10, which finishes at 17. The answer is 14.

**Returning the last processor's finish.** The processor that starts last isn't always the last to finish. In the third example it finishes at 10, but the answer is 12. In the first example it does finish last. So keep the largest.

### Cost

With `n` processors there are `4n` tasks. Sorting both lists takes O(n log n) time, and the loop after it takes O(n). The sorted copies take O(n) space.
