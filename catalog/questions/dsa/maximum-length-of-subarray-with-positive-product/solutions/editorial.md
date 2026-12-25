## Check every run

One negative value makes a product negative, and the next one makes it positive again. So a run that looks bad now may turn good later.

A subarray is a run of neighbours. The simplest plan is to try them all: pick a start and stretch the run one value at a time.

We never need the product itself, which could be huge. Negatives cancel in pairs. So a run with no zero is positive when it holds an even count of negatives. A run with a zero multiplies to 0, and so does every longer one.

The picture below checks `[-3, 2, -1, 0, 4]`. The grid has a cell for every run: row is where it starts, column where it ends. Each cell holds the count of negatives, and even counts are green. Watch the 0 rule out whole stretches of a row.

<figure data-figure="every-run"></figure>

It is correct, because every run is counted or ruled out by a zero. But 100,000 values make about 5 billion runs. That is O(n²) time and O(1) space, which is too slow.

## Two running lengths

Take all the runs that end at one value, and add the next value to each. Every run gets one longer. A positive value keeps all the signs, and a negative value flips them all.

The picture below shows both cases for four runs. Watch where the longest run of each sign goes.

<figure data-figure="extend"></figure>

All the runs grow together, so a shorter run never catches up with a longer one of the same sign. That leaves two lengths to keep at each value:

- `pos`, the longest run ending here with a positive product
- `neg`, the longest run ending here with a negative product

A positive value adds one to each. A negative value makes them trade places, then adds one. A zero sets both back to 0.

A length of 0 means there is no such run. A new run can still start at the value itself, and its length of 1 is `pos + 1` when `pos` is 0. But when `neg` is 0, there is no negative run to grow or flip, so that length stays 0.

The picture below walks the same example. The two boxes hold the old lengths, coloured by the sign each run takes next. Watch the colours swap at the -1: the negative run we kept becomes the answer.

<figure data-figure="walk"></figure>

### Why nothing is missed

The best run ends somewhere. At each value we know the longest positive run ending there, and `best` keeps the largest one seen. Forgetting the shorter runs is safe, because each stays behind a longer one with the same sign.

Dropping a value from the front is a tempting shortcut when a stretch has an odd count of negatives. On `[1, 2, -3, 4, 5]` that gives 4, but `[2, -3, 4, 5]` is still negative. The answer is 2.

There are two smaller traps. On `[-7]` the answer is 0, so don't grow a `neg` of 0 into a positive run. And at a negative value, work out both new lengths before you change either one.

### Cost

Each value takes a few additions and comparisons, so the time is O(n). Only three numbers are kept, so the space is O(1). Building each answer from the one just before it is dynamic programming, here with two numbers in place of a whole table.
