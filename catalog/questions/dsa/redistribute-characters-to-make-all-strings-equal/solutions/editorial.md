## Count each letter, then check the counts

A move can put a letter almost anywhere, so there are a huge number of ways to move. We need to answer without trying them.

The direct way is to try every move, then every move after that, until the words match or no new arrangement is left. Each move can pick any letter, any other word and any position there. The number of arrangements grows far too fast to search, even for a few short words.

Look instead at what a move can't do. It carries a letter from one word to another, and never makes or destroys one. So the count of each letter, over all the words together, never changes. The picture below counts the second example, `["hi", "ih", "h"]`. Watch each letter add a box to its own row.

<figure data-figure="count-letters"></figure>

Now suppose the words do end up the same. Then every word holds the same number of `h`, and the same number of `i`. So each letter's copies must go out in equal shares, one share per word, with none left over. The next picture tries that with the same counts.

<figure data-figure="short-share"></figure>

That is the whole check. Divide each count by the number of words, and look at the remainder. If any remainder isn't 0, the answer is `false`. A letter that never appears has count 0, which leaves no remainder, so it does no harm.

So one reading of the words replaces the whole search.

### Why it's correct

A letter with copies left over makes the answer `false`, because moves can't change its count.

If no letter has copies left over, moves can always finish the job. When one word has too many of a letter, another word has too few. One move carries a copy across, and we repeat until every share is right. The picture below gives out the shares for the first example, `["mop", "pom", "omp"]`.

<figure data-figure="equal-shares"></figure>

The order of the letters is no obstacle. To change a letter's place, move it to another word, then move it back to the right position. With only one word there is nothing to match, so the answer is `true`. The check agrees: dividing by 1 never leaves a remainder.

### Where it goes wrong

It's tempting to ask only for enough copies, at least one for each word. The picture below shows that idea on `["aa", "a"]`.

<figure data-figure="enough-copies"></figure>

Asking for exactly one copy per word is wrong too. `["ttt", "t"]` has four copies of `t`, and both words can become `tt`.

Checking only the total length misses more. `["ab", "cd"]` has 4 letters, which is 2 for each word. But there is only one `a`, so only one word can hold it. Each letter must share out on its own.

### Cost

Counting takes one step for each of the `L` letters in all the words. The check then looks at no more than 26 counts. That is O(L) time. We keep at most 26 counts, however long the words are, so it is O(1) space.
