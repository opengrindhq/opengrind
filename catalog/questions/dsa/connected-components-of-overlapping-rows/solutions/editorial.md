## Walk from row to row

Two rows can be in one group and share nothing at all. A chain of other rows may join them. So comparing two rows on their own can't tell you whether they belong together.

We can follow the chains. Start from one row and compare it with every row not reached yet. Each row that shares at least `k` distinct values joins the group, and waits for its own turn. When no row is waiting, the group is complete. Then start again from the next row not reached.

To compare two rows, take each value of the first and search for it in the second. Keep a list of the values found, so that a repeat isn't counted again.

The picture below runs this on the fourth example. Watch how row 3 gets in: it shares only 20 with row 0, but row 1 brings it in.

<figure data-figure="walk"></figure>

Each walk collects one whole group, so the number of walks is the answer.

This is correct, but each comparison is slow. Two rows of 100 values take up to 10,000 checks. With 100 rows there are 4,950 pairs, so that is about 50 million checks. In general it is O(n² m²) time. The group numbers, the waiting rows and the shared values take O(n + m) space.

## Join pairs and merge groups

Searching a whole row for each value is the waste. Turn each row into a set of its distinct values first. A set answers "is this value here?" in one step, so two rows take about 100 checks, not 10,000. It also drops the repeats.

The walk could use these sets too. But there is a way to count groups without walking: look at each pair once, in any order, and merge groups as joins appear.

Start with every row in a group of its own, so `groups` is `n`. Every row points at a parent. A row that is its own parent is a root, and names its group. When two rows join, follow the parents from each one to its root:

- **Different roots:** these are two groups. Point one root at the other, and take one from `groups`.
- **The same root:** the rows are already together. Nothing changes.

This is called union-find. The picture below runs it on the same example. Watch rows 1 and 2: they join, but no arrow is added, because both already lead to one root.

<figure data-figure="join"></figure>

Here `groups` goes from 5 to 2. Four pairs join, but only three of them merge two groups.

### Why nothing is missed

Every pair is compared, so every join is seen. Each join in a chain puts its two rows under one root, so the whole chain ends under one root. Roots merge only on a join, so rows with no chain between them stay apart.

Three shortcuts break this:

- **Counting a repeat twice.** In `repeats-do-not-count`, the rows `[1, 1, 1]` and `[1, 2, 3]` share one distinct value, not three. With `k = 2` they stay apart.
- **Taking one away for every join.** The fourth example has four joined pairs, so 5 − 4 gives 1. The answer is 2.
- **Comparing only neighbouring rows.** In the first example, row 3 joins row 0, and the rows between them don't help.

### Cost

There are about n²/2 pairs, and comparing two sets takes up to `m` steps. The time is O(n² m): about 500,000 checks at most. Finding roots adds little, because each climb shortens the path for the next one.

The sets hold up to `m` values for each row, which is O(n m) space. The C++ and Java code keeps a yes or no for each value from 1 to 100 instead. There, `m` in both costs becomes 100, the largest value.
