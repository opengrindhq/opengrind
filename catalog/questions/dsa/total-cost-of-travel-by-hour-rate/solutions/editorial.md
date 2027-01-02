## Count the paid hours, then split them by rate

Two small things can go wrong here. A trip rarely ends on an exact hour, and the price of an hour depends on how many came before it.

### The slow way

Go through the trip one hour at a time. While there are minutes left, charge one more hour and take 60 minutes away. The first `n` hours cost `r1` each, and the ones after that cost `r2`.

This is correct, and it is how you would do it by hand. A trip of 1,000,000 minutes takes 16,667 passes. That is still quick, so speed is not the problem. But each pass repeats what the last one did, and two sums can replace them all.

### Only two numbers matter

Every hour inside the first `n` costs the same, and so does every hour after them. So we don't need to visit the hours. We only need how many are paid, and how many of those come after the first `n`.

The picture below walks the first example. Watch each paid hour get its price, in the colour of its rate.

<figure data-figure="split"></figure>

### Counting a started hour

Dividing the minutes by 60 and dropping the rest counts only the full hours. A trip that has started another hour must pay for that one too. Yet a trip that ends exactly on the hour must not.

Adding 59 minutes before the division handles both. The picture below shows why it has to be 59.

<figure data-figure="add-59"></figure>

This is called rounding up, or taking the ceiling. A trip of 0 minutes works too: 59 divided by 60 gives 0 hours, so the cost is 0, as in `example-3`.

### When the trip ends early

If the paid hours are no more than `n`, they all cost `r1`, and the later rate plays no part.

<figure data-figure="inside-first"></figure>

The check is needed. Without it, the second example charges all 3 hours at 10, then adds 1 − 3 = −2 hours at 4. That gives 22, not 10.

### Why it's correct

The count includes an hour exactly when the trip used some part of it. Each paid hour is then either among the first `n` or after them, never both. So each one is charged once, at its own rate.

The easy mistake is to forget the leftover minutes. The picture below shows it on the test `round-down-trap`.

<figure data-figure="dropped"></figure>

### Cost

There is one division, one comparison and a few sums, however long the trip is. That is O(1) time. The code keeps one number, the count of paid hours, so the space is O(1). The largest possible cost is 166,670,000, which fits in a 32-bit integer.
