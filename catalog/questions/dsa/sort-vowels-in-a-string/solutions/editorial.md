## Sort the vowels and put them back

The consonants must not move, but the vowels sit between them. If we sort the whole string, everything moves.

So lift the vowels out first. Walk the string and note each vowel and its position. Sort the vowels by character code. The list of positions doesn't change, so the first sorted vowel goes to the first vowel position, the second to the second, and so on.

The picture below runs this on the fourth example, `teAspOOn`. Compare the two rows at the top: the vowels change places, and the positions under them don't.

<figure data-figure="refill"></figure>

It is correct, because the vowel positions are filled from left to right with vowels that never go down in code. No other position is written.

Sort by code, not by the alphabet. A sort that ignores case leaves `aA` as it is, but the answer is `Aa`.

With `n` letters, the sort takes O(n log n) time. The positions and the vowels take O(n) space. That is fast enough for 100,000 letters, and it is a good first answer.

## Count the vowels, then write them back

The sort works out which vowel comes before which. But there are only ten vowels, and their code order is known before we read a single letter: `A E I O U a e i o u`. All we need from the string is how many there are of each.

So read the string once and count. In the picture below, watch the lower row. The ten vowels never move, only the numbers under them grow.

<figure data-figure="count"></figure>

Now go along that row and write each vowel as many times as it was counted. This gives `pool`, the same line of vowels the sort gave us. Walk the string once more. Copy each consonant, and at each vowel position take the next vowel from `pool`.

<figure data-figure="write"></figure>

Sorting by counting equal items, with no comparisons, is called counting sort.

### Why it is correct

`pool` holds one vowel for each vowel position, because both come from the same letters of `s`. So it runs out exactly when the last vowel position is filled. It is in code order, so the vowels in the answer are too. Each consonant is copied to its own position.

Three slips break this:

- Listing the vowels as in the alphabet, `A a E e` and so on. On `s = "uoiEAa"` that gives `AaEiou`, but the answer is `AEaiou`.
- Counting only lowercase vowels. On `s = "UE"` nothing moves, but the answer is `EU`.
- Writing each vowel once and forgetting its count. On `s = "ourselves"` there are four vowel positions but only three different vowels, so `pool` runs out.

### Cost

One pass counts the letters and one pass writes the answer, so the time is O(n). Each letter is compared with at most ten vowels, which is a fixed amount of work.

The counts need only ten entries, however long the string is. `pool` and the new string grow with the string, so the space is O(n).
