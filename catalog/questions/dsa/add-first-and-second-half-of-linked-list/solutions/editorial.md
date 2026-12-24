## Split, then add from the end

Each half is a number, and an addition starts at its last digit. But a linked list only leads forward, so the last digit is the hardest one to reach.

Turning each half into an integer looks like a way out. But a half can hold 50,000 digits, and a 64-bit integer holds about 19. So we add one place at a time, as on paper.

### The slow way

Count the nodes, so we know where the halves end. Then, for every place, walk from the head to the digit needed in each half.

That is correct, but it walks past the same nodes again and again. With 100,000 nodes there are 50,000 places. The two walks for one place take about 100,000 steps, so the total is about 5 billion. That is O(n²) time.

### Copy once, then read from the end

In an array, any digit can be read at once. So we walk the list one time and copy each digit into an array, `digits`. No digit is ever walked to again.

The array's length also tells us where to cut. The first half has `split` digits, which is half the count, rounded up. The picture below does both on the first example.

<figure data-figure="copy"></figure>

Now put `i` on the last digit of the first half and `j` on the last digit of the second. At each step, add the two digits and the carry. Write the ones digit of the total in `out`, carry the ten, and move `i` and `j` one place left.

Watch the last step in the picture below. The second half has run out, so only the first half still adds a digit.

<figure data-figure="columns"></figure>

A carry can be left when both halves have run out. It is a digit of the sum too, so the loop goes on until it is written. The picture below shows this on 99 + 99.

<figure data-figure="last-carry"></figure>

The digits in `out` start with the ones digit, but the answer must end with it. So we build the list by putting each digit in front of the ones before it.

<figure data-figure="build"></figure>

### Why it is right

`i` and `j` start on the two ones digits and move together, so they sit on the same place until the second half runs out. From then on, `i` moves alone. Each written digit is final, because a carry only moves left. The largest total is 9 + 9 + 1 = 19, so the carry is never more than 1.

### The traps

- **The middle node.** Round down in place of up, and `odd-split-trap` fails. The list 1, 2, 3 becomes 1 + 23, but it should be 12 + 3.
- **The last carry.** Stop as soon as both halves run out, and `carry-trap` fails. Then 99 + 99 gives 98, but the sum is 198.
- **Leading zeros.** A half may start with zeros, so the sum may too. Drop them from the end of `out`, but keep one digit. Otherwise `leading-zero-trap` fails: 00 + 01 gives 0, 1, but the answer is 1.

The picture below shows the last rule on a list of zeros.

<figure data-figure="zeros"></figure>

An empty list writes nothing, so we add a single 0 to `out`. A list of one node has an empty second half, so the answer is that one digit.

### The cost

Each node is copied once, each digit is added once, and each digit of the sum becomes one node. That is O(n) time. For 100,000 nodes, that is a few hundred thousand steps in place of 5 billion.

The array holds n digits, and `out` holds about half as many. So the extra space is O(n).
