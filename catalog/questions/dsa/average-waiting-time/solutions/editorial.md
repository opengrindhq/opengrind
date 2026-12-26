## Serve the customers in one pass

Cooking times are given, but a wait is more than cooking. A customer may first stand in line, and how long depends on everyone ahead.

The slow way works through the line again from the first customer, for every customer. That finds the minute each dish really starts. It is correct, but 100,000 customers cost about 5 billion steps. That is O(n²) time and O(1) space.

A tempting shortcut is to average the cooking times. The picture below tries it with one customer who orders at 1 and cooks for 4, and another who orders at 2 and cooks for 1. Watch the minute the second dish is placed in.

<figure data-figure="ignore-the-line"></figure>

So we do need the minute each dish really starts. But the slow way repeats most of its work. **The dishes before this one matter only through the minute the last of them is ready.** That is the minute the cook is free, so we carry that one number along. Each dish then needs two rules:

- It starts at the later of two minutes: when it was ordered, and when the cook is free.
- It is ready after its cooking time. That is the new minute the cook is free.

The wait is the ready minute less the order minute. The picture below runs this on the first example. Watch the "free" arrow: the next dish never starts to its left.

<figure data-figure="line-up-dishes"></figure>

The third customer orders at 7, the minute the cook becomes free. Both minutes are the same, so nobody waits in line.

Sometimes the cook runs out of dishes. In the second example the cook is free from 7, but the next order comes at 9. The picture below shows why we take the later minute and don't just add up cooking times.

<figure data-figure="cook-idle"></figure>

### Why nothing is missed

A dish can't start before it is ordered, and it can't start while the cook is busy. From the later of those two minutes, nothing holds it back. So each start is exact, and so is each ready minute, which the next customer uses. The first customer is right because the cook begins free.

### Two slips at the end

The average is often a fraction. For `[[1, 3], [2, 2], [3, 1]]` the waits are 3, 4 and 4. They add up to 11, and 11 ÷ 3 is about 3.67. Dividing as whole numbers gives 3, which is wrong.

The sum can also be huge. If 100,000 customers order together and each dish takes 10,000 minutes, the waits add up to about 50 trillion. Keep the sum in a 64-bit number.

### Cost

Each customer takes a few sums and one comparison, so this is O(n) time. We store only the free minute and the sum of the waits, so it is O(1) space.
