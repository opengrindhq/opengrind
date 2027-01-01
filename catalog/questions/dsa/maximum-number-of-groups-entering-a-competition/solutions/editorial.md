## Sort, then deal out the groups

Each group must win twice: more students and a larger total. Chasing both rules at once is hard. A high grade placed early can block every group after it.

Start with the head counts. To fit many groups, keep each one small. The first needs at least 1 student, the second at least 2, the third at least 3.

Now choose who goes where. Sort the grades and deal them out from the smallest: one student, then two, then three. Each group has one more student than the group before, and none of them has a lower grade. Grades are at least 1, so the extra student always adds something. The larger total comes for free.

The picture below deals out the fourth example. Each colour is one group. Watch the totals grow under the row, and watch what happens to the last two students.

<figure data-figure="deal"></figure>

Two students can't make a group of four. Every student needs a group, so they join the last one. That group gets bigger on both counts, and no group comes after it to beat.

Sorting `n` grades takes O(n log n) time. The sorted copy takes O(n) space.

## Count how many group sizes fit

Look back at what decided the answer. The totals grew every time, whatever the grades were. We only stopped because we ran out of students. So we need neither the sort nor the grades, only how many students there are.

The groups use 1, then 2, then 3 students, and so on. Two groups need 3 students, three need 6, four need 10. Keep adding the next size while the sum fits. Taking the smallest step that is allowed each time is a greedy choice.

The picture below counts the same eight students. Each row is one group, and a cell's number says how many students are needed to reach it. Watch where the last row breaks off.

<figure data-figure="count"></figure>

### Why this is the most

No split can do better. In any valid split, the sizes grow by at least one each time, starting from at least 1. So `k` groups use at least `1 + 2 + ... + k` students, which is `k * (k + 1) / 2`. If that is more than we have, `k` groups are impossible.

And when it does fit, dealing from the smallest grade builds those `k` groups. The limit is always reached.

### The exact fit

Three students with grades `[4, 9, 2]` fill groups of 1 and 2 exactly. The answer is 2. A loop that compares with `<` instead of `<=` refuses the exact fit and returns 1.

### Cost

The sizes add up quickly: 446 groups already use 99,681 students. So the loop runs about √(2n) times, which is O(√n) time. It keeps three numbers, so it is O(1) space.

The sums 1, 3, 6, 10 are called triangular numbers.
