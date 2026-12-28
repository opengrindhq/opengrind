## Turn each string into a reduced fraction

One number can be written in many ways. `0.(3)`, `0.3(3)` and `0.(33)` are all one third. So comparing the brackets, or their lengths, tells us nothing.

### Why the digits can't be compared

The simplest idea is to write out the digits. Take the first forty of each number and compare them. The picture below tries it on `5.(9)` and `6.`.

<figure data-figure="digit-by-digit"></figure>

The first digit already differs, and so does every digit after the dot. Yet the two numbers are equal. More digits won't help. We need a form that has no endless part.

### Make the endless part cancel

Look at the repeating block of `0.1(36)` alone, as 0.363636 and so on. A hundred copies of it have the same digits after the dot. Watch what the subtraction does to them.

<figure data-figure="cancel"></figure>

**A shifted copy has the same endless digits, so subtracting one from the other removes them.** What is left is an integer.

The block has two digits, so we shifted two places. That gave 100 copies, and 100 - 1 = 99. A block of `b` digits is worth itself over `10^b - 1`, which is `b` nines in a row. So `(3)` right after the dot is 3 over 9, and `(0042)` is 42 over 9999.

### The whole string

The digits before the block are easy. Move the dot past the `a` non-repeating digits, which makes `10^a` copies. Now a plain integer stands before the dot, and the block starts right after it. Add the two, then divide by `10^a` to get back to one copy:

- top: `head × nines + block`
- bottom: `10^a × nines`

Here `head` is the integer part and the non-repeating digits, read together as one integer. With no block, the top is just `head` and the bottom is `10^a`.

The two fractions may still look different, as 135 over 990 and 1350 over 9900 do. So divide each top and bottom by the largest number that divides both, their greatest common divisor (gcd). Watch the last two rows.

<figure data-figure="worksheet"></figure>

### Back to the nines

The rule needs no special case for nines. The block of `5.(9)` is worth 9 over 9, which is 1.

<figure data-figure="nines-gone"></figure>

### Why it's correct

The subtraction is exact, so each top and bottom is exactly the number written. Every fraction has only one simplest form. So two strings write the same number exactly when their simplest pairs match. No rounding happens, because every step uses integers.

Two slips break it:

- Comparing before dividing by the gcd. `0.(3)` gives 3 over 9 and `0.(33)` gives 33 over 99, so equal numbers look different.
- Leaving `10^a` out of the bottom. Then `2.5(9)` becomes 26, not 2.6.

### Cost

A string has at most thirteen digits. Reading them and finding the gcd takes a small, fixed amount of work, so this is O(1) time and O(1) space.

The top can reach about a million million, for `9999.9999(9999)`. That needs a 64-bit integer in C++ and Java. A plain JavaScript number holds it exactly.
