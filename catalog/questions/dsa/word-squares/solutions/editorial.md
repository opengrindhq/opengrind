## Scan every word at each row

A finished square is easy to check. The hard part is that with 1000 four-letter words there are a trillion ways to fill four rows.

So we fill one row at a time, and never place a word that already breaks the square. Row `k` must read the same as column `k`. The rows above have each put one letter in that column, so the first `k` letters of row `k` are fixed before we choose it.

At each row, read those letters down the column. Check every word in the list, and try each one that starts with them. When all the rows are filled, save the square. Then take the last word back and try the next one. If no word fits, take a word back early. Placing, going deeper and undoing like this is called backtracking.

The picture below runs it on the fourth example. The blue letters down a column are the start the next row must have.

<figure data-figure="check-every-word"></figure>

Nothing is missed: at each row we skip only words that break the rule with the rows above. Every saved square is right, because each row was matched to its column when it was placed.

### Match every letter, not only the first

The last row of a three-letter square has two fixed letters, and both must match. The picture below runs code that checks only the first. Under `day` and `aha` it places `yes`, where the row must start with `ya`.

<figure data-figure="one-letter-check"></figure>

The test `first-letter-only` catches this. The words `abc`, `bxy` and `cxx` make no square, but that code returns one.

### Cost

Call `P` the number of partial squares the search builds, counting the empty one, the dead ends and the full squares. `P` depends on the words. At each one, the scan compares up to `n` letters of all `W` words, so it takes `O(P · W · n)` time. In the picture, 7 rows each check 4 words, which makes 28 checks.

The rows and the fixed letters at each depth take `O(n²)` space, besides the answer.

## Look rows up by prefix

The scan asks the same question at every row: which words start with these letters? Most words don't, and we check them all again anyway.

The words never change, so we can answer that question once, before the search. File each word under every way it can start. The first letters of a word are called a prefix, so this table is a prefix index. `dad` goes under no letters, `d`, `da` and `dad`.

<figure data-figure="file-words"></figure>

Now a row reads its fixed letters and opens one entry. That entry holds exactly the words that fit. If there is no entry, nothing fits, and we go back at once.

The picture below is the same search on the same words. Watch the tinted entry: it is all that the row looks at.

<figure data-figure="read-one-entry"></figure>

### Why it's correct

An entry holds every word with that start and no others. So each row tries the same words the scan would have kept, in the same order. The search finds the same squares.

Words stay in their entries after use, because a square may repeat a word. Code that skips words already placed fails `reuse-same-word`: the word `zz` makes a square only with itself.

### Cost

Filing `W` words under `n + 1` starts of up to `n` letters takes `O(W · n²)` time and space. After that, each partial square costs at most `O(n²)`, for reading the start or copying a full square. The total is `O((W + P) · n²)` time.

`P` is the same as before, but a row no longer pays for all `W` words. On the test with 1000 random four-letter words, the scan checks about 95 million words. The entries hand back about 98 thousand. A trie, a tree with one letter on each branch, can hold the same entries and share the repeated letters.
