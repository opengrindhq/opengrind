## Build the answer from its digits

It is easy to test whether a number is a palindrome. What's hard is reaching the next one down, because palindromes of long numbers are far apart.

The simplest way is to count down. Subtract one, test the result, and repeat until it reads the same both ways. From 12321 that takes 100 steps to reach 12221.

Each pair of digits makes the gap up to ten times wider. With 10,000 digits, the number of steps can itself have about 5,000 digits. No computer finishes that.

### Palindromes in order

Call the first half of the digits the left half, middle digit included. The right side only repeats it, so each left half makes exactly one palindrome of that length. A larger left half makes a larger palindrome.

The picture below lists some palindromes in order. Watch their left halves count up by one.

<figure data-figure="order"></figure>

So we never search. **Take one from the left half and copy it back.** No left half lies between the two, so no palindrome is skipped. The next picture does this for 12321.

<figure data-figure="lower"></figure>

With an even length there is no middle digit, and every digit of the left half is copied. For `1221`, 12 becomes 11 and the answer is 1111.

### Borrowing from a zero

`s` can have thousands of digits, so its left half doesn't fit in an ordinary integer. We subtract on the digits, as on paper.

Start at the last digit of the left half. A 0 can't go lower, so it becomes 9 and we borrow one from the digit on its left. The first digit above 0 drops by one and ends the walk. There always is one, because the first digit is never 0.

The picture below does this for `12021`.

<figure data-figure="borrow"></figure>

It is tempting to change only the middle digit, and to give up on this length when it is 0. The test `middle-borrow-trap` catches that. It would return 9999, but 11911 is larger and still below 12021.

### When the first digit drops to zero

A left half of 1, or 1 followed by zeros, is the smallest one there is. Taking one from it leaves a 0 in front, as the picture below shows for `101`.

<figure data-figure="shorter"></figure>

Without a check for that 0, `101` gives 090, which isn't allowed. The test `leading-zero-trap` catches it.

The largest number with one digit fewer is all nines, and that is always a palindrome. So `11` gives 9 and `1001` gives 999.

The input `1` has no shorter length to fall back on. Its answer is 0, so the code treats it on its own.

### The cost

The walk visits each digit of the left half at most once, and copying it back is one more pass. So the time is O(n) for n digits, where counting down grew tenfold with every two digits. The left half and the answer are new strings, so the space is O(n).
