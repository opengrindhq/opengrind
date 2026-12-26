## Write the digits, then do k rounds

The rules are easy to follow. What's hard is the size of the number: 100 letters can give 200 digits.

The direct way is to build that number as an integer, then divide by 10 to get its digits. If the number fits, each round is one walk over its digits. But in C++, Java and JavaScript it doesn't fit. Even a 64-bit integer stops near 19 digits, and JavaScript's numbers are exact only to about 15. Ten letters can already give 20 digits.

**The rounds never ask for the number itself, only for its digits.** So keep the digits as text. The picture below writes them for `hello`. Watch how a letter such as `l` adds two digits.

<figure data-figure="write-digits"></figure>

Now round 1 is one walk over the text. Turn each character back into a digit and add it to a total. For `hello` that gives 25, and round 2 makes it 2 + 5 = 7. The next picture walks a shorter text, for `ijk` with `k = 1`. One of its digits is a 0.

<figure data-figure="round-one"></figure>

### The rounds after that

The total is small, whatever the string. The letter that adds the most is `s`: its position is 19, and 1 + 9 is 10. So 100 letters give at most 1,000, which fits any integer.

That means the later rounds don't need text. Dividing by 10 gives the last digit as the remainder, and the quotient is what is left. Do this until nothing is left. The picture below does this for `zz` with `k = 3`, where round 1 gives 2 + 6 + 2 + 6 = 16.

<figure data-figure="later-rounds"></figure>

Round 1 is already done, so the loop runs `k - 1` times. Two mistakes are easy here:

- Returning after round 1. For `ijkl` with `k = 2`, round 1 gives 15, but the answer is 6.
- Doing one round too many. For `ijk` with `k = 1` the answer is 12, so no later round may run.

### Adding a position whole

It is tempting to skip the text and add the positions: 26 for `z`. The next picture runs that idea on `ijk` with `k = 1`, where the answer is 12.

<figure data-figure="position-added-whole"></figure>

It works for `a` to `i`, whose positions have one digit. From `j` on, each letter adds too much.

### Why it's correct

Each letter writes exactly the digits of its position, in order. So the text holds the digits of the number, and round 1 adds each of them once. Each later round cuts every digit off the last total once. After `k` rounds in all, the total is what the question asks for.

### Cost

Writing the text and adding its digits takes at most 200 steps each. A later round adds at most four digits. So the time is O(n + k) for `n` letters, and the text takes O(n) space.

The big integer would not be noticeably slower at this size. What the text saves is needing a type that can hold 200 digits.
