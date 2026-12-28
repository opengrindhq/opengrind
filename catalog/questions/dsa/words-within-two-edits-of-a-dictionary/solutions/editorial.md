## Compare each query with each word, stopping at three mismatches

A word can be changed in a huge number of ways. A word of 100 letters has about 3 million different results after two changes. Making them all and looking each one up would be far too slow.

But we never need to search for the changes. We know both words, so we can ask a simpler question: where do they differ?

### Count the differences

A change replaces one letter and moves nothing. So the letter at position 0 has to match the other word's letter at position 0, and so on. Where the letters differ, that position needs a change of its own. Where they are the same, it needs none.

So the fewest changes between two words is the number of positions where they differ. That number is called the Hamming distance.

The picture below reads `cold` and then `warm` against `bolt`, one letter at a time. Watch the count, and watch what happens to the last letter of `warm`.

<figure data-figure="count"></figure>

`cold` ends with a count of 2. The limit is "at most two", so it is kept. For `warm`, the third difference settles it. The count only ever goes up, so we stop reading there.

### One fit is enough

A query word has to be close to one dictionary word, not all of them. So go through the dictionary and stop at the first word that fits. If none fits, leave the query word out.

The picture below does this for three query words. Each row of the table is one query word. Watch which cells get crossed out.

<figure data-figure="walk"></figure>

`torn` shows both rules. It fails against `lamp`, but that rules out only `lamp`, so we try `cork` with a fresh count. That fits, so `torn` is kept, and `mint` is never compared. `mole` has to fail against all three words before it is out.

### Why it is correct

The count is exactly the number of changes a pair needs. So a pair fits when its count is 2 or less. Stopping early is safe, because a count of 3 can't come back down. A query word is dropped only after every dictionary word has failed.

The usual slip is testing for fewer than two differences. That drops `cold`, which is exactly two changes from `bolt`. The other is to go on after a fit. Then a query word close to three dictionary words is added three times.

We take the query words in order and add each one at most once. So the answer keeps their order, and a repeated query word is judged again each time it appears.

### Cost

Take `q` query words, `d` dictionary words and `n` letters in each. At worst every letter of every pair is read, so the time is O(q × d × n). With 100 of each, that is a million comparisons at most, which is fast.

Stopping early doesn't change that worst case, since words that nearly match are read to the end. For unrelated words it helps a lot: most pairs end after three or four letters.

Apart from the answer, we store only a count and a few positions, so the extra space is O(1).
