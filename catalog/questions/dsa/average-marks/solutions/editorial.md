## Deal the total out in threes

Adding three marks is easy. The part that goes wrong is the fraction: this question drops it, and many people round it.

To see what gets dropped, think about what an average is. It is what each mark would be if all three were equal. So put all the points in one pile, then deal the pile into three equal shares.

Each round takes 3 points and gives one to each share. When fewer than 3 points are left, no full round is possible, so we stop. The number of rounds is the whole part of the average.

The picture below deals out the marks 8, 8 and 7, which add up to 23. Watch what is left at the end.

<figure data-figure="deal-rounds"></figure>

Seven full rounds use 21 points. The 2 points left over are the fraction, two thirds of a point for each share. We drop them, and the answer is 7.

If `M` is the largest total, one test case takes up to `M / 3` rounds. For `T` test cases that is O(T × M) time. The list we return takes O(T) space. Totals here are at most 300, so this passes, but larger marks would mean more rounds.

## Add the marks and divide by 3

Counting how many times 3 fits into the total is what division does. So one division replaces all the rounds.

For each test case, add the three marks, divide by 3 and keep the whole part. Then join the letter, a space and that number. Python writes this division as `//`. In C++ and Java, dividing two integers already drops the fraction. JavaScript needs `Math.floor`, because its `/` keeps the fraction.

The picture below runs this on the third example. Watch the last row, where the total doesn't split evenly.

<figure data-figure="divide-once"></figure>

### Why it's correct

If the whole part is `w`, three shares of `w` fit in the total, and three shares of `w + 1` don't. That is exactly the whole part of the average. The marks are never negative, so dropping the fraction always rounds down. Rows are handled from first to last, so the strings come out in the right order.

### Two near misses

The first is rounding to the nearest whole number. The picture below does that on the same example.

<figure data-figure="rounds-up"></figure>

Two rows come out right, so a quick test can miss it. It fails whenever 2 points are left over.

The second is dividing each mark by 3 before adding. On the marks 1, 2 and 3 the whole parts are 0, 0 and 1, which add up to 1. The right answer is 2. Each division can drop a fraction, so add first and divide once.

### Cost

Each test case takes two additions and one division, however large the marks are. So the time is O(T). The returned list holds one short string for each test case, so the space is O(T).
