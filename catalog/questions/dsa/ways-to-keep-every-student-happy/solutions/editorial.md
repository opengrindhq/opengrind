## Try each group size

A class of `n` students has 2ⁿ possible groups, far too many to test one by one. And every student cares about the size of the whole group, so we can't decide them one at a time.

So fix the size first. Take one student with threshold 3. The picture below shows them at every size, picked and left out.

<figure data-figure="one-student"></figure>

No size gives this student a choice. Below 3 they must stay out. Above 3 they must be picked. At exactly 3 they are unhappy either way, because the size is neither larger nor smaller than 3.

The same holds for everyone. For a size `k`, the students with a threshold below `k` must be picked, and the others must stay out. So each size gives at most one group, and counting groups means counting the sizes that work.

A size `k` works when two things hold:

- No student has a threshold of exactly `k`.
- Exactly `k` students have a threshold below `k`. They are the group, so there must be `k` of them.

The picture below tries every size on `nums = [1, 6, 3, 1, 6, 1, 6]`. The orange line is at height `k`. Blue columns are below it, and red ones end on it.

<figure data-figure="try-sizes"></figure>

Watch size 3. Three students are below the line, so the count looks right, but the student on the line spoils it.

The sizes run from 0 to `n`, so the empty group and the whole class are both tried. This is correct, because no size is skipped. But each of the `n + 1` sizes reads the whole class again. That is O(n²) time and O(1) space, too slow for 100,000 students.

## Count from left to right

When the size grows from `k` to `k + 1`, the students who were below it are still below it. The only new ones are those with threshold exactly `k`. So we don't need to read the class again. We need to know how many students have each threshold.

Every threshold is between 0 and `n - 1`, so a threshold can be used as a position in a list. The list `freq` has a place for each number from 0 to `n`. One pass over the class fills it.

<figure data-figure="tally"></figure>

Now walk the sizes from left to right. Keep one number, `below`: how many students have a threshold under the current size. It starts at 0. At each size `k`, both checks are ready: `freq[k]` must be 0, and `below` must equal `k`. Then add `freq[k]` to `below` for the next size.

In the picture below, read one column at a time. The bottom row is `below` at each size.

<figure data-figure="walk-sizes"></figure>

The same three sizes pass as before: 0, 4 and 7. This time each check looks at two numbers and not at the whole class.

### The traps

Both checks are needed. With one student and `nums = [0]`, nobody is below size 0, so the empty group seems to work. But that student has threshold 0, and a group of 0 is not smaller than 0. The answer is 1, not 2.

The walk must include size `n`. No threshold reaches `n`, so the whole class always works. That is also why the answer is never 0. This is the reason `freq` has `n + 1` places.

### Cost

One pass fills `freq`, and one walk visits `n + 1` sizes with constant work at each. That is O(n) time. The list `freq` takes O(n) space.
