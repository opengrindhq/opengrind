## Recount the pairs for every value

A number may appear all over the array and still never sit after the key. So counting numbers isn't enough. What counts is where each one sits.

The answer is one of the numbers in the array. The simplest way is to try them all. Take one number, read every pair of neighbours, and count the pairs that go from the key to that number. Then do the same for the next number, and keep the highest count.

The picture below runs the first example, where the key is 7. The grid has a row for each number tried and a column for each pair. Watch how much of it fills up.

<figure data-figure="recount"></figure>

This is correct, because every number gets a full count. But each row reads the same six pairs again. The second 3 even repeats a count we already had.

With `n` numbers, that is `n` reads of about `n` pairs: O(n²) time. It needs only a few variables, so O(1) space.

## Count the followers of the key in one pass

One pair can only ever help one number: the second number in the pair. So when we read a pair, we can credit that number straight away. There is no need to ask about each number in turn.

That takes one count for each number found after the key. A hash map holds them: we look up a number and get its count.

Read each pair once:

- If the first number is the key, add one to the count of the second.
- If not, move on.

Then compare the counts and return the number with the highest.

The picture below runs the same example. Watch the pairs: each is settled the moment it is read. Three start with 7 and are counted. The other three are crossed out.

<figure data-figure="tally"></figure>

### Why nothing is missed

Every time a number follows the key, the two form one pair of neighbours. The pass reads each pair exactly once, so each count is exact. A number that never follows the key gets no count, and it can't be the answer.

Two details break near-misses:

- **The key can follow itself.** In `[5, 5, 5, 2]` with key 5, there are two pairs from 5 to 5 and one from 5 to 2. The answer is 5. Code that passes over the key as a follower returns 2.
- **The last number starts no pair.** In `[3, 5, 3, 5, 3]` with key 3, the last 3 has nothing after it. The loop must stop one position early, or it reads past the end.

### Cost

The pass reads `n - 1` pairs, with one map update at most for each. Comparing the counts takes at most one look per different follower. Together that is O(n) time on average, since a map update takes constant time on average.

The map holds one count for each different follower, which can be close to `n` of them. So the space is O(n).
