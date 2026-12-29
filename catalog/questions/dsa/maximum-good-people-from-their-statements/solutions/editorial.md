## Try every group of good people

Everyone makes claims, but a claim only helps if we know the speaker is good. And who is good is the very thing we are asked.

So don't work it out from the claims. Guess it. Pick a group of people, call them good, and call everyone else bad. Now every claim is simply true or false.

Which claims have to be true? Only the ones made by the good people. A bad person may lie or tell the truth, so nothing they say can rule the guess out. The picture below tests one guess on the first example.

<figure data-figure="one-guess"></figure>

### Every guess, by counting

Each person is good or bad, so `n` people give `2^n` guesses. With at most 15 people that is 32,768, few enough to test them all.

To list them, give each person one binary digit: 1 for good, 0 for bad. Person 0 has the rightmost digit. Then counting from 0 to `2^n - 1` makes every guess exactly once. Using a number as a set like this is called a bitmask.

The picture below runs all eight guesses of the first example. Watch the bottom row. A guess turns green when it beats the best size so far, and red when a good person's claim is false. A group no larger than the best is skipped before any claim is read.

<figure data-figure="every-guess"></figure>

### Testing a person's claims in one step

Reading one person's claims one by one takes `n` steps. The digits do it at once.

Before the guessing starts, store two numbers for each person. `says_good[i]` has a 1 for everyone that person `i` calls good. `says_bad[i]` has a 1 for everyone they call bad. A claim can then be false in only two ways:

- Someone called good is left out: `says_good[i] & ~group` is not zero.
- Someone called bad is in the group: `says_bad[i] & group` is not zero.

If both are zero, everything this person says is true. The picture below shows the tests made for the same guesses, one good person at a time.

<figure data-figure="claim-digits"></figure>

### Why it's correct

The people who can really be good form one of the `2^n` groups, and we skip a group only when it can't beat the best. A group passes exactly when all its members' claims are true, which is the rule in the question.

Both tests are needed. In `trap-bad-claim`, person 0 calls person 1 bad and nobody else speaks. Check only the "good" claims and all three people pass, giving 3. The answer is 2.

The best must start at 0, not 1. In `cycle-of-claims`, every group with someone in it contains a false claim, so nobody can be good.

### Cost

There are `2^n` groups, and each tests at most `n` people in constant time each. That is O(2^n × n) time, about 490,000 tests for 15 people. The two numbers kept for each person take O(n) space.
