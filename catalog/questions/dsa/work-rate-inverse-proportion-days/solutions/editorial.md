## Scale the days by the crew ratio

The sum is short, but two things go wrong. It is easy to turn the ratio upside down, or to lose part of a day.

### The slow way

Count the work first. Call the work one worker does in one day a **worker-day**. In the second example, 3 workers take 5 days, so the job is 3 × 5 = 15 worker-days.

Now let the new crew work through it, one day at a time. Each day, 2 workers take 2 worker-days off the job. When less than a full day's work is left, they share it and finish partway through the day.

That is correct, but it takes one step for each day. With 10,000 workers, 10,000 days and a new crew of one, that is 100 million steps.

### One division does it

**The job is the same number of worker-days for any crew.** Every day takes the same amount off it. So one division replaces all those steps: the total work, divided by the size of the new crew.

The picture below hands the 15 worker-days of the second example to the new crew. Each box is one worker-day. Watch the last box, which has to be split.

<figure data-figure="same-work"></figure>

In code that is `workers_before * days_before / workers_after`. It is the same as the old days times the ratio of old crew to new crew, 5 × 3/2. When one number goes up and the other goes down so that their product stays fixed, they are in **inverse proportion**.

### Why it's correct

Every worker does one worker-day each day. So a crew of `workers_after` does `workers_after` worker-days a day. The division finds the one number of days that gives exactly the total. A crew of the same size gets the same number of days back.

### The trap: the ratio upside down

More workers must mean fewer days. Multiplying the days by new over old does the opposite. The picture below shows it on the first example, where 5 workers become 10.

<figure data-figure="wrong-way"></figure>

To check any answer, multiply it by the new crew. You must get the total work back.

### The trap: a lost part of a day

The answer is often not a whole number. Integer division throws the fraction away. The picture below shows the test `fractional-days`, where 2 workers take 3 days and the new crew has 7.

<figure data-figure="part-day"></figure>

In Python, `/` keeps the fraction and `//` drops it. In C++ and Java, dividing one `int` by another drops it too. So turn the first number into a `double` before the sum. Rounding at the end is just as wrong: in the second example, the answer is 7.5 days, not 8.

### Cost

One multiplication and one division, whatever the input: O(1) time and O(1) space. Against working day by day, it saves up to 100 million steps.
