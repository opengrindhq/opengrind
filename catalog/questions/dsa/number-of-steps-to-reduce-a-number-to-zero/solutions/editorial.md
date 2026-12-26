## Follow the rule step by step

The rule leaves nothing to choose, so the code is only a loop. The real question is whether the loop is short enough. Subtracting one at a time from a million would take a million steps. How much does halving save?

### The loop

Keep two values: the number, and a count of steps. While the number is above zero, look at the remainder when it is divided by two. Remainder 0 means even, so halve it. Remainder 1 means odd, so subtract one. Either way, add one to the count.

The picture below runs this on the second example, 25. Watch what follows each subtraction: it is always a halving, until the number is zero.

<figure data-figure="walk"></figure>

### Why it is short

One less than an odd number is even. So there are never two subtractions in a row, and every halving throws away half of what is left.

Binary shows exactly what each step costs. Halving drops the last binary digit, which is a 0. Subtracting one from an odd number turns its last 1 into a 0. So every step works on the last digit, and a digit that is dropped never comes back.

The picture below is the same run, on the digits of 25. Watch the green cells fill in from the right.

<figure data-figure="last-digit"></figure>

A 0 costs one step, the halving. A 1 costs two, a subtraction and a halving. The first digit is the exception: once its 1 is subtracted, the number is zero and there is nothing to halve.

A number up to a million has at most 20 binary digits. The loop never takes more than 38 steps there.

### Why it is correct

The loop does what the rule says and counts every step it does, so the only places to slip are the ends. Zero never enters the loop, so it returns 0. Code that stops at one and always adds the last step returns 1 for zero, and the test `already-zero` catches it. Code that stops at one and adds nothing is one step short, as the test `one` shows.

A tempting shortcut is to return the number of binary digits, since each halving drops one. That misses the subtractions. On 6, which is 110 in binary, it returns 3, but the answer is 4.

### A count without the loop

The green cells give a formula for any number above zero. Every digit except the first is halved away, and every 1 is subtracted once. So the answer is the number of digits, minus one, plus the number of ones. For 25 that is 5 − 1 + 3 = 7. Zero needs its own check, because the formula doesn't hold there.

### Cost

Each binary digit costs at most two steps, and a number `n` has about log₂ n digits. So the loop takes O(log n) time. It stores the number and the count, which is O(1) space.
