## Count the factors of 5 one number at a time

We want the end of a number too big to write down. Even `30!` has 33 digits, and `10000!` has tens of thousands. So don't multiply. Ask where a zero at the end comes from.

Each zero is one factor of 10, and 10 is 2 × 5. So the number of zeros is the number of 2 and 5 pairs we can make from the factors of `n!`.

The picture below shows where those factors are, for `n = 30`.

<figure data-figure="enough-twos"></figure>

Every row of five numbers has one multiple of 5 and at least two even numbers. Some numbers hold more than one 5, such as 25. But multiples of 4 are more common than multiples of 25, multiples of 8 more common than multiples of 125, and so on. So the 2s never run out first, and every 5 makes one zero.

Now we only have to count the 5s. Take each number from 1 to `n` and divide it by 5 for as long as it goes evenly. In the picture below, each step finds one 5. Watch 25: it takes two steps.

<figure data-figure="number-by-number"></figure>

This is correct, because every number is checked and every 5 in it is counted. It takes O(n) time. The checks are `n`, and the divisions that find a 5 add at most `n / 4` more. It keeps only a few numbers, so it is O(1) space.

But four of every five numbers hold no 5 at all, and we look at them anyway.

## Add n divided by each power of five

We know where the 5s are before we look. Every fifth number is a multiple of 5, every 25th is a multiple of 25, and so on. So one division counts all the numbers that hold a first 5, and the next counts all those that hold a second.

The picture below fills the same boxes as before, but a row at a time.

<figure data-figure="whole-groups"></figure>

So add up `n // 5`, `n // 25`, `n // 125` and so on, and stop when the power is larger than `n`. For 30 that is 6 + 1 = 7. Dividing by growing powers of a prime like this is known as Legendre's formula.

### Why each 5 is counted exactly once

Take 25, which holds two 5s. It is counted once as a multiple of 5 and once as a multiple of 25: twice in all. In the same way, a number holding three 5s is counted by the first three divisions and no others. No 5 is missed and none is counted twice.

The trap is stopping too early. With only `n // 5`, the test with `n = 25` gives 5, but the answer is 6. With `n // 5 + n // 25`, the test with `n = 125` gives 30, but the answer is 31, because 125 = 5 × 5 × 5 holds a third 5. A loop has no such limit.

### Cost

The power grows five times larger on each pass, so there are about log₅ `n` passes. For the largest `n`, 10,000, that is five. Each pass does constant work, so this is O(log n) time. Only the total, the power and the count are kept, so it is O(1) space.
