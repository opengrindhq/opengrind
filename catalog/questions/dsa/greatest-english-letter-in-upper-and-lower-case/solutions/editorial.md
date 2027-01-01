## Look for each letter's other form

Spotting the greatest letter is easy. The hard part is that it only counts if its other form is somewhere in the string too.

So take each letter of `s` and search the string for its other form. For `r` that is `R`. For `U` it is `u`. If the search finds it, the letter counts. Keep the greatest one that counts, in uppercase.

The picture below runs this on the fourth example, `rUzXRuw`. Watch the grid under the string. Each step fills one more row with the letters that search had to read.

<figure data-figure="search-each"></figure>

Every letter is tested, so the answer can't be missed. But the same letters are read again and again. For `n` letters, each search may read all `n`, so this is O(n²) time. Only the best letter and a few variables are stored, so it takes O(1) space.

## Collect the letters, then scan the alphabet from Z down

Each search asks the same kind of question: "is this letter in the string?" We can prepare for that. One pass over `s` puts its letters into a set, a collection that tells us at once whether it holds an item.

Now we don't have to test the letters in the order the string gives them. There are only 26 letters in the alphabet, so we choose the order: greatest first. Then the first letter with both forms in the set is the answer.

In the picture below, each capital has its lowercase form right under it. Letters in the set are blue. Watch for the first letter with both forms in blue.

<figure data-figure="scan-down"></figure>

`U` ends the run. `R` has both forms too, but it is smaller, so we never check it.

### Why it's correct

We reach a letter only after every greater letter has failed. So the first one that passes is the greatest that passes. If all 26 fail, no letter has both forms, and we return an empty string.

The order matters. Walking through the string and returning the first letter that has both forms gives `B` on `bBaAcC`. The answer there is `C`.

### Cost

Building the set reads each letter of `s` once, which is O(n) time. The scan is at most 26 steps, however long the string is. So the total is O(n) time. The set holds at most 52 different letters, so the space is O(1).
