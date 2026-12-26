## Decide which values to keep

A run must be consecutive, so it looks as if we must search the list for a good run. But we may delete first, and that changes the task.

### Try every deletion

The simplest way follows the statement. Each element is either kept or deleted, so try every combination, and check every run in what is left.

Each extra element doubles the number of combinations. Ten elements give about a thousand. A hundred give 2 multiplied by itself a hundred times, far too many to try.

### What a deletion does

Deleting a number closes the gap, so its neighbours stand side by side. **Any numbers we choose can become one run: delete everything else.** So we never search for one. We only decide which values to keep.

The picture below deletes from the first example, one number at a time. Watch the sum of each row.

<figure data-figure="gather"></figure>

Deleting a negative number raises the sum. Deleting a positive one lowers it.

### Add up the set

A run can't hold a value twice. So put the positive numbers in a **hash set**, a collection that keeps one copy of each value, and add up what it holds.

Watch what happens at the second 2.

<figure data-figure="collect"></figure>

A 0 changes no sum, so it can be left out too.

This replaces all those combinations with a few passes over the list.

### When nothing is positive

Then the set is empty, but a run needs at least one number. The next picture shows which one to keep.

<figure data-figure="none-positive"></figure>

So check this case first. If the largest number is 0 or less, return it.

### Why it is correct

Two facts together give the answer:

- **No run can do better.** It holds each positive value once at most, and its other numbers add nothing.
- **One run does that well.** Keep one element for each value in the set and delete the rest.

With nothing positive, every number in a run is 0 or less. So no run's sum is above its largest number.

### Two wrong turns

A **sliding window** is the usual tool for a run without repeats. It moves over the list as it stands, so it never deletes from the middle. The picture shows it on `[1, 2, 2, 3]`, the test `window-trap`.

<figure data-figure="window"></figure>

Adding every positive number counts repeats too. On `[2, 2, 3]`, the test `positives-trap`, that gives 7. A run can hold only one 2, so the answer is 5.

### Cost

Finding the largest number reads the list once, and filling the set reads it once more. Adding to a hash set takes constant time on average, so the time is O(n).

The set can hold every number when all are positive and different, so the space is O(n). Here values stop at 100, so it never holds more than 100 of them. That is why the Java solution can use an array of flags as its set. The C++ solution uses a sorted set, where adding takes a few more steps.
