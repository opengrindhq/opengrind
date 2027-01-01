## Play the rounds one by one

The rules are easy to follow. What's hard is that we don't know which round is the final one until we get there.

So start by doing what the statement says. In each round, find the earliest copy of every letter and delete it. Keep the string from before the round. If the round leaves nothing, that kept string is the answer.

The picture below plays `abcabba`. Each row is the string at the start of one round, and the crossed letters are the ones that round deletes.

<figure data-figure="rounds"></figure>

This is correct, but slow. A round deletes only one copy of each letter, so there are as many rounds as the most common letter has copies. Call that number `m`. Each round searches the string of length `n` up to 26 times, so the time is O(26 × n × m). With 500,000 copies of one letter, that is 500,000 rounds over a string of 500,000. The space is O(n) for the working copy.

## Keep the last copy of each top letter

Look at one letter, say `a`. Round 1 takes the first `a`, round 2 takes the second, and round 3 takes the third. The other letters never change this.

So **a letter's copy number is the round that deletes it**. We can know every round without playing any. Read the string once and count the copies of each letter as they come.

The picture below writes that number under each letter. Watch the largest number: it is the round that empties the string.

<figure data-figure="stamp"></figure>

The round that empties the string is the top count, the number of copies the most common letter has. A letter is still standing when that round starts only if two things hold:

- Its letter has the top count. A letter with fewer copies is used up in an earlier round.
- It is the last copy of its letter. The copies before it went in earlier rounds.

So the first pass stores two things for each letter: its count and the position of its last copy. A second pass goes through the string again and keeps each letter that passes both tests.

<figure data-figure="keep"></figure>

### Why the order comes out right

The second pass reads `s` from left to right, so the kept letters are already in the order of the string. Listing them from `a` to `z` instead would be wrong. In `abcabba`, the last `b` comes before the last `a`, so the answer is `ba`.

Keeping the first copies is the other easy mistake. On `abba` it gives `ab`. But round 1 deletes exactly those two copies, and `ba` is what remains.

### Cost

Both passes read each letter once and do constant work on it, so the time is O(n). The counts and last positions take 26 slots each, and the answer has at most 26 letters. That is O(1) space.
