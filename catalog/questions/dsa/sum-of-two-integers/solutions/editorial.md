## Repeat XOR and carry until none is left

Without `+`, the tools at hand are the bit operators. Each works on every column at once, but on each column alone. Adding needs more than that: a column that makes 2 carries into the next one.

Adding in binary by hand shows the rule. Two zeros make 0, a one and a zero make 1, and two ones make 0 with a 1 carried one column left. You could copy that a column at a time: 32 passes for every sum, with the carry kept in a variable. There is a way to do every column at once.

Two operators split the rule in two. XOR (`^`) gives 1 where exactly one of the two bits is 1. So `a ^ b` is every column added with nothing carried. AND (`&`) gives 1 only where both bits are 1: the columns that make a carry. A left shift by one (`<< 1`) moves each carried 1 under the column it goes to. Together:

`a + b` equals `(a ^ b) + ((a & b) << 1)`

Call the two parts `total` and `carry`. Adding them is the same task as before, so do it the same way. Repeat with `a = total` and `b = carry` until `carry` is 0. Then nothing is left to carry, and `total` is the sum.

The picture below runs it on 7 and 1, the test `carry-chain`. Watch the green 1 in `carry`: each step it moves one column left, until `a` and `b` share no 1 and `carry` is 0.

<figure data-figure="carry-loop"></figure>

### Why it is right

Each pass keeps the sum of the pair the same, since `total + carry` is `a + b`. So when `carry` is 0, `total` alone is the answer.

The loop must stop. `a & b` has no 1 below the lowest 1 of `b`, and the shift moves it a column higher. So the lowest 1 of `b` climbs at least one column every pass. In 32 bits it runs off the top within 32 passes, and `b` is 0.

### Negative numbers

Computers store negative numbers in two's complement. In 32 bits, -k is stored as 2^32 - k, so -1 is 32 ones. Binary adding then works for negatives too, as long as a carry out of the top bit is dropped.

Java's `int` and JavaScript's bit operators work on 32 bits, so that carry falls away by itself. C++ does the same with `unsigned int`, because shifting a negative plain `int` left is not defined before C++20.

Python's integers have no top bit. -1 acts as if it had ones without end on the left, so on the test `minus-one-and-one` the carry would move left forever. The Python code keeps the low 32 bits with `mask = 0xFFFFFFFF`, on `a` and `b` at the start and on every carry. At the end, a value with bit 31 set stands for a negative number -k. `a ^ mask` flips its 32 bits, which gives k - 1, and `~` turns that into -k, since in Python `~x` is `-x - 1`.

### The traps

XOR alone drops every carry. On `equal-positive`, 6 and 6, it returns 0.

One round is not enough either, because adding a carry can make a new carry. One round on `carry-chain` returns `total ^ carry`, 6 XOR 2, which is 4, not 8. In the picture, 4 is the second step's total, and its carry is still 4.

### Cost

At most 32 passes of a few bit operations each: O(w) time for w-bit integers, which is O(1) here. It keeps a few integers, so it takes O(1) space.
