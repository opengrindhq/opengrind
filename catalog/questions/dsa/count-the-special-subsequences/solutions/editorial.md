## List every pick

One value can belong to many special subsequences, and there can be far too many to list for a long array. But on a short one we can list them, and that shows how they grow.

Call a set of positions we keep a pick. Every pick on its way to being special is at one of three stages:

- it has only 0s,
- it has 0s, then 1s,
- it has 0s, then 1s, then 2s, so it is special.

Read the array from left to right. Each value either gets skipped or joins a pick it fits. A 1, for example, fits a pick of only 0s, and it fits a pick that already ends in a 1. A 0 can also start a pick by itself.

The picture below runs this on the fourth example, `[2, 0, 1, 0, 2, 1, 2]`. Each column holds the picks at one stage, named by their positions. Blue picks were copied from the same column and took one more value. Orange picks came from the column before, or are a 0 alone.

<figure data-figure="picks"></figure>

The last column ends with 7 picks, and that is the answer. It is correct, because every value was offered to every pick it fits, and no two picks use the same positions.

The trouble is the size. A column can more than double each time its value comes again. That makes O(2^n · n) time and space. An array of 40 values can already have over a trillion special picks.

## Keep one total for each stage

The answer is only how many picks the last column has. And how many picks a column gains doesn't depend on which picks they are, only on how many there are. So throw the picks away and keep three totals.

Say `zeros`, `ones` and `twos` count the picks at each stage. When a value arrives, only the total for its own stage changes:

- **Each pick already there has two choices:** skip the value or take it. So the total doubles.
- **Each pick at the stage before can take it too,** and enters this stage. So add that total. A 0 has no stage before it, but it can start a pick alone, so add 1.

That gives `zeros = 2 × zeros + 1` for a 0, `ones = 2 × ones + zeros` for a 1, and `twos = 2 × twos + ones` for a 2.

The picture below is the same run with totals in place of picks. The blue total is doubled and the orange one is added. The grid keeps every column for you to look back at, but the code only needs the last one.

<figure data-figure="totals"></figure>

Solving a problem from stored answers to smaller ones like this is called dynamic programming. The smaller problem here is the same array, cut off just before the current value.

### Why it's correct

After each value, each total is exactly the size of its column in the first picture. The picks that skip the new value, the picks that take it from the same stage, and the picks that enter with it are three separate groups. Together they are all the picks there can be, so nothing is missed or counted twice.

The easy mistake is to forget the doubling for 2s: `twos = twos + ones`. On `[0, 1, 2, 2, 2]` that gives 3, because a pick that has a 2 never takes another. The answer is 7.

Reduce each total modulo `10^9 + 7` as you go. Doubling and adding give the same remainder either way, and the numbers stay small.

### Cost

Each value does one small sum, so this is O(n) time. Only three totals are kept, so it is O(1) space.
