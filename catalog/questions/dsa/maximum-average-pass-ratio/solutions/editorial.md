## Scan every class for each student

One extra student always lifts the class they join, but not every class by the same amount. The hard part is choosing where the lift is biggest.

The number of classes never changes. So the average is largest when the ratios add up to the most, and each student should add as much as possible. Call the rise from one more student a class's **gain**. A class with `p` of `t` passing goes from `p / t` to `(p + 1) / (t + 1)`, and the gain is the difference.

So place the students one at a time. For each one, work out the gain of every class, and pick the largest. After the last student, average the ratios.

The picture below runs this on the fourth example. The green part is the rise the chosen class gets. The orange parts are the rises the others would have had. Watch the grid fill up below.

<figure data-figure="scan"></figure>

The answer is right; the next part shows why. But every student costs a check of all `n` classes. That is O(extra_students × n) time and O(n) space. With 100,000 of each, it is 10 billion checks.

## Keep the classes in a heap by gain

Giving a student to one class changes nothing in the others. Their gains are the same as before, so there is no reason to work them out again.

We only need to find the largest gain quickly. A **max-heap**, also called a priority queue, does that. It keeps its largest item in front, and it takes an item out or puts one in with O(log n) work.

Put every class in the heap, ordered by gain. For each student, take the front class out, add the student, work out its new gain, and put it back. In the picture below, watch how only one column moves in each step.

<figure data-figure="heap-walk"></figure>

### Why the largest gain is safe

Taking the best option now, and never undoing it, is called a greedy choice. It needs a reason.

In a class with `t - p` students failing, the gain works out to `(t - p) / (t × (t + 1))`. An extra student leaves the top the same and makes the bottom bigger. So a class's gain shrinks with every student it takes, or stays 0 if everyone passes.

That means passing over a class never hides a bigger gain behind it. Taking the largest gain each time collects the largest ones there are, and no other plan can add up to more.

### Where it goes wrong

The lowest ratio is not the largest gain. The picture below gives each student to the lowest class instead.

<figure data-figure="lowest-first"></figure>

The highest ratio after adding is wrong too. On the same example, it gives every student to class 2, where everyone already passes. The average doesn't move at all.

Another slip is to keep the old gain after a class takes a student. That class then stays in front and takes all the rest.

### Cost

Building the heap takes at most O(n log n) time. Each student costs one take and one put, O(log n) each. The total is O((n + extra_students) log n) time. The counts, the gains and the heap take O(n) space.
