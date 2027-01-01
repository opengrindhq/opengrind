## Check every substring

A longer substring can fail and then work again. Take `100111` from position 0. `10` counts, and `100` does not. But read on to the end, and `100111` has the four ones its two zeros need. So we can't stop at the first failure.

The simplest way is to check them all. Fix a start, add one character at a time, and keep the zeros and ones. Compare the ones with the square of the zeros after each character.

The picture below does this on the first example. Each cell of the grid is a substring: its row is the start, its column the end. Watch how many ones a second zero asks for.

<figure data-figure="every-substring"></figure>

This is correct, because no substring is skipped. But a string of 40,000 characters has about 800 million of them. That is O(n²) time and O(1) space, which is too slow.

## Fix the start, then try each number of zeros

Fix a start, and put the ends in groups by how many zeros they give. A group begins at one zero and runs to just before the next. Inside it, every further character is a one.

So the needed number of ones stays the same while the ones only grow. Once one end in the group works, every later one does too. We need only the first end that works, and a subtraction gives the count.

Where is that first end? With `z` zeros we need `z × z` ones, so the substring needs at least `z + z × z` characters. The end must be far enough for that length. It must also have reached the group's first zero. The later of the two is the first end that works.

If the next zero comes before that, the group gives nothing. The group with no zeros begins at the start itself and always counts.

The picture below runs this on `100111`. Each step settles one group of cells in a row. Watch the step that stops a row early: two zeros need six characters, and only five are left.

<figure data-figure="by-zero-count"></figure>

### Why we can stop early

The shortest length grows with the square of the zeros: 2, 6, 12, 20. Once it doesn't fit in what is left of the string, no larger number of zeros fits either. For 40,000 characters, that leaves at most 199 numbers of zeros above none, however many zeros the string has.

### Traps

An exact match counts, since the rule says "at least". On `01`, a check for more ones than the square returns 1, but the answer is 2.

Substrings with no zeros count too. On `11`, leaving them out returns 0, but the answer is 3.

A group can also end before the substring is long enough. The subtraction can then drop below zero, so count zero instead. On twenty zeros in a row, adding those negative numbers gives a total below zero, but the answer is 0.

### Cost

Listing the positions of the zeros first lets us find each group's ends in one lookup. That list takes O(n) space.

For each start we try at most about √n numbers of zeros, each in constant time. So the time is O(n√n). For 40,000 characters that is at most 8 million steps, in place of 800 million.
