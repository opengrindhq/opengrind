## Count matches with repeated search

The strings don't affect each other, so each one needs only its own count. The hard part is getting that count right, because two matches can share letters.

The plain way is to try every position in a string and compare the letters there with the target. That finds every match. A language's built-in search does the same job: give it a position to begin at, and it returns the first match from there on, or says there is none.

One search gives one match. To count them all, we search again. The question is where to begin.

### Where the next search begins

Take `banana` and the target `ana`. The first match starts at position 1 and ends at position 3. The next one starts at position 3, on the last letter of the first.

So the next search can't begin after the match ends. It begins one position after the match began. That start is all we have finished with.

The picture below runs this on the fourth example. Watch the blue match and the green one in `banana`: they share a letter, and both are counted.

<figure data-figure="search-again"></figure>

### Why no match is missed

A search returns the first match at or after the position it begins at. So every position it passes over has no match. The next search begins one after the match it found, so no position is skipped without being settled. Each search begins further along than the last, so no match is counted twice.

### Keep the best string

Now go through the strings in order. Keep the best string so far and its count. A new string replaces it only when its count is higher.

<figure data-figure="keep-best"></figure>

On a tie, the string we already hold came first, so it stays. Replacing on an equal count would return `lol` instead of `hello` in the second example.

The best count begins at -1, below any real count. So the first string always becomes the best, even when it has no match. If no string contains the target, the first one is the answer.

### The built-in count

Many languages can count a target in one call, such as `s.count(target)` in Python. But that call goes on after the end of each match, so it never uses a letter twice. The picture below uses it on the same strings.

<figure data-figure="built-in-count"></figure>

It sees one match in `banana` where there are two. Every string that contains `ana` then ties at one, and `canal` wins only because it comes first.

### Cost

Let L be the total length of all the strings and m the length of the target. There are at most L positions to try, and each may compare up to m letters. That is O(L · m) time.

At the limits L is a million and m is 100, so at most about 100 million letter comparisons, all inside the built-in search. On ordinary text, most positions fail on an early letter.

We keep one string, two counts and two positions, so it is O(1) extra space.
