## Keep a reduced running total

Two fractions with different bottoms count pieces of different sizes, so their tops can't simply be added. Adding tops and bottoms separately fails too: `1/2+1/2` would give 2/4, which is just one half again. The bottoms keep changing along the string, and the answer must be irreducible.

### First, one bottom for all

The plain way is to multiply all the bottoms together and write every fraction over that product. Add the tops, then reduce once. For `5/6+1/4+1/4` the bottom is 6 × 4 × 4 = 96, and the top is 80 + 24 + 24 = 128. Dividing both by 32 gives 4/3.

It works, but it reads the fractions twice. The product also grows fast: ten fractions over 10 give a bottom of ten billion, too big for a 32-bit integer.

### One addition at a time

**A total is a fraction too, so we can add the next fraction to it and reduce at once.** That reads the string once. It takes about as many steps, but the numbers stay small.

First, the addition. Cut both fractions into boxes of one size.

<figure data-figure="same-boxes"></figure>

Call the total `total_top/total_bottom` and the next fraction `n/d`. Then the top of the sum is `total_top * d + n * total_bottom`, and its bottom is `total_bottom * d`. This is called cross-multiplying.

Next, reduce the sum. Watch what happens to the value when we count columns, not boxes.

<figure data-figure="columns"></figure>

Now do both for every fraction, starting from 0/1.

<figure data-figure="walk"></figure>

### The largest number that divides both

This number is the greatest common divisor, or gcd. Euclid's algorithm finds it. Any number that divides 64 and 48 also divides what is left when 64 is divided by 48, which is 16. And any number that divides 48 and 16 also divides 64. So both pairs have the same largest divisor, and we can replace the pair 64, 48 with 48, 16, and then with 16, 0. When the second number is 0, the first is the gcd: 16.

Python and C++ have it built in. The Java and JavaScript code writes it as a short function. The top can be negative, so take the gcd of its size without the sign.

### Taking a fraction away

Taking a fraction away is the same as adding it with a negative top.

<figure data-figure="signs"></figure>

A first fraction with a minus sign works the same way: `-1/2` is added to 0/1 with a top of −1.

### Why it's correct

Each addition is exact, and dividing the top and the bottom by one number keeps the value. So after every step the total is exactly the value read so far. We divide by the largest number that fits both, so the two results share only 1. That makes the final total irreducible, with nothing left to do at the end.

Two slips give wrong answers:

- **Losing the minus.** `1/4-3/4` then becomes 1/1, not −1/2.
- **Never reducing.** `1/2+1/2` then gives 4/4. The value is right, but the answer must be 1/1.

### Cost

For k fractions we do k additions and k reductions on small numbers. That is O(k) time. We keep one total, so the space is O(1), apart from the list of matches Python builds first.

How small are the numbers? Every bottom from 1 to 10 divides 2,520, so the total is always a number of 2,520ths. Once reduced, its bottom is at most 2,520. A sum before reducing has a bottom of at most 25,200.
