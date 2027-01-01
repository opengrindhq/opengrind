## Ask every worker for every crossing

The rules for the bridge are clear. The hard part is that the crowd on each bank keeps changing, because picking up and putting down go on at the same time as crossings.

Two facts about each worker are enough to follow that: the bank they are on, and the minute they are ready. A clock holds the minute the bridge is free. Then repeat:

1. Look at every worker who is ready. Anyone on the right bank goes ahead of the left bank.
2. On the same bank, take the largest `left + right`, and the larger number on a tie.
3. Move the clock past that crossing. Note when the worker's next step, a pick or a put, will end.
4. If nobody can cross, move the clock to the next minute when some worker is ready.

Skip a worker on the left once `n` workers have been sent. There is no box left for them.

The picture below runs this on the fourth example. Each column is a minute. The top row is the bridge.

<figure data-figure="scan"></figure>

It follows the rules exactly, so it is correct. But every crossing looks at all `k` workers. There are `2n` crossings, and at most `2n` waits, so it takes O(n × k) time and O(k) space. For 10,000 boxes and 10,000 workers, the crossings alone need 200 million looks.

## A clock and four heaps

Most of those looks are wasted. At any moment a worker is waiting or working, on one bank or the other. Each of these groups only has to answer one question:

- Of those waiting on the left, or on the right, who is least efficient?
- Of those picking up, or putting down, who finishes first?

Each question asks for the first item of a changing group. A heap, also called a priority queue, keeps that item on top, and adds or removes one in O(log k). So keep four of them.

To make the comparison simple, sort the workers by `left + right` first. Keep equal sums in their original order. Now a larger position always means a less efficient worker, ties included.

Each time the bridge is free:

1. Move everyone who has finished by now into the waiting heap of their bank.
2. If someone waits on the right, the top of that heap crosses back.
3. Otherwise, if boxes remain, the top of the left heap crosses to the right.
4. Otherwise, jump the clock to the first finish among those working.

The picture below runs this on the same example. Watch minute 3, where the right bank goes first, and minute 5, where the clock jumps.

<figure data-figure="clock"></figure>

### Why it is correct

While nobody can cross, nothing changes until someone finishes a step. So the jump skips no choice.

Step 1 runs before any choice. So each waiting heap holds everyone the rules allow at that minute, and its top is the worker the rules name. At minute 8, workers 0 and 1 finish picking up together. Both must be in the heap before we choose.

### The left bank must wait

It is tempting to send a free worker from the left whenever boxes remain. At minute 3 of this example, worker 0 is free on the left and worker 2 holds a box on the right. Sending worker 0 first breaks the rule, and the answer becomes 12 instead of 11.

The answer is also not when all the work ends. Worker 0 is still putting down the last box after minute 11, but the box has already reached the left bank.

### Cost

Sorting takes O(k log k). Each of the `n` boxes needs two crossings, and each crossing moves one worker through a few heap steps. In total that is O((n + k) log k) time. Every worker is in at most one heap, so the space is O(k).
