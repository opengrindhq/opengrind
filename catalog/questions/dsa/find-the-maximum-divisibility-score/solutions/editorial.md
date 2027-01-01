## Write down every score, then choose

Each divisor's score is a plain count. The slip comes at the end, when two divisors share the top score.

One divisor's score has nothing to do with another's. So take them one at a time. Divide every number by the divisor and look at the remainder, what is left over. A remainder of 0 means it divides evenly, and adds one to the score.

The picture below does this for the first example. Each row is one divisor, and each step fills in one remainder.

<figure data-figure="every-remainder"></figure>

Now every score is written down, and the highest is 2. Both 4 and 3 have it. So go over the divisors once more and take the smallest one with the top score.

<figure data-figure="choose-smallest"></figure>

This is correct, because every divisor meets every number and nothing is guessed. Trying every pair like this is called brute force. With `n` numbers and `m` divisors it makes `n × m` divisions, so it takes O(n × m) time. At most that is 1000 × 1000, one million, which is fast. The list of scores takes O(m) space.

## Count the matches for each divisor

We don't need the whole list of scores. A divisor that has lost once can never win later, because whatever beat it still does.

So keep only the best divisor so far and its score. A new divisor takes over in two cases:

- its score is higher, or
- its score is the same and the divisor is smaller.

The picture below runs this on the fourth example. Watch the two boxes of what the code keeps, and which divisor gets crossed out.

<figure data-figure="best-so-far"></figure>

### Why it is correct

After each step, the kept divisor is the right answer for the divisors seen so far. A new divisor either beats it by the rule or doesn't. So after the last one, the kept divisor is the answer for the whole list.

### Two traps

Checking only for a higher score keeps whichever tied divisor is listed first. On `nums = [35]` with divisors 7 then 5, both score 1. That code returns 7, but the answer is 5.

The best score must start below 0, since 0 is a real score. Take `nums = [1]` with divisors 2 and 3, where nothing divides evenly. Suppose the best divisor starts at -1 and the best score at 0. Neither divisor beats 0, and neither is smaller than -1. So the code returns -1, not 2.

### Cost

The divisions are the same as before, so this is O(n × m) time. Only the best divisor, its score and the current count are kept, so it is O(1) space.
