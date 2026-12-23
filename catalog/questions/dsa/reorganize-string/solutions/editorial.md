## Place the letter with the most copies left

Any single copy is easy to place. The trouble comes at the end, when all that's left is copies of one letter.

We could try every arrangement. But ten different letters already have over 3 million, so we need a rule that picks the right letter each time.

Here is a rule that sounds fair: take the smallest letter that differs from the last one. The picture below runs it on `abbccc`. Watch the pile of `c`, the biggest one.

<figure data-figure="smallest-first"></figure>

The rule spent `a` and `b` early, and `c` needed them as gaps. So the biggest pile is the urgent one. At each place, skip the letter just placed, and take the letter with the most copies left. This is a greedy choice: it takes the best-looking letter now and never goes back.

The picture below runs it on the same letters. The grey pile is the one that must wait.

<figure data-figure="most-left"></figure>

### Why it never misses

A letter gets stuck only when it has too many copies for the places left. Placing the biggest pile brings that pile down. If the biggest pile has to wait, the letter that goes instead makes a gap for it. So if the letters fit at the start, they still fit after every step.

Some strings have no arrangement at all. The picture below runs the same rule on `aaab`.

<figure data-figure="stuck"></figure>

### Cost

With `n` letters and `k` different ones, each place looks at `k` counts. That is O(n × k) time, and `k` is at most 26. The answer takes O(n) space. A max-heap, which hands over the biggest pile first, makes each choice O(log k).

## Fill every other place first

The rule above compares piles at every place. We can fix every place in advance instead, if we know how many copies fit.

Cut the row into pairs of places. Two equal letters in one pair would touch, so each pair holds at most one copy. An odd length leaves one place over, which can hold one more. So no letter may have more than `n / 2` copies, rounded up.

The picture below shows this on `aaabc`, where `a` is exactly at the limit.

<figure data-figure="limit"></figure>

So check the limit first. If the most common letter is over it, return an empty string. Otherwise write out the letters pile by pile, biggest first. Fill places 0, 2, 4 and so on, then go back for places 1, 3, 5.

The picture below runs this on `aabbbcc`. Watch `a`, which starts near the end and carries on at place 1.

<figure data-figure="fill"></figure>

### Why it's correct

Copies two places apart never touch. The only danger is a letter that goes past the end and comes back round to its own first copy. That takes as many copies as the limit allows. The first pile would have at least as many, and would fill every even place alone. So no other letter could be that one, and nothing touches its own copy.

Two shortcuts break this:

- **Skipping the limit check.** On `aaab`, the third `a` lands on place 1, between the first two.
- **Not starting with the biggest pile.** On `abbbc` in alphabetical order, `b` takes places 2, 4 and 1, so two copies touch.

### Cost

Counting and filling each touch every letter once. Sorting handles at most 26 counts. That is O(n) time, and O(n) space for the answer.
