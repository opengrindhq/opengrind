## Try every subset of positions

Listing subsequences is easy. The hard part is that different positions can spell the same text. In `aba`, keeping only the first `a` or only the last one gives `a` both times.

The simplest plan ignores that at first. Keep or drop each letter, in every possible way. For `n` letters that is 2 × 2 × … = 2^n ways.

One number can hold a whole set of choices. Each of its binary digits says whether to keep one letter. Such a number is called a bitmask. Counting from 0 to 2^n - 1 goes through every way once.

Put each text in a set, which keeps equal texts once. Then sort the set. The picture below runs this on `aba`. Watch for the crossed-out box.

<figure data-figure="all-choices"></figure>

Nothing is missed, because every choice is tried. But repeats are built and then thrown away. For twelve equal letters, 4,096 texts are built and only 13 are kept.

There are up to 2^n texts. Sorting them takes about n × 2^n comparisons, and each comparison reads up to `n` letters. So the time is O(n² × 2^n). The set takes O(n × 2^n) space.

## Extend one letter at a time, skipping repeats

Two equal letters make a repeat when they compete for the same place in the text. So try each different letter once in each place, and no repeat is ever built.

Build the text one letter at a time. Each place may take any letter that comes later in `s` than the last one taken. Record the text, go on from it, then come back and try the next letter. This is backtracking.

At each place, keep a small set of the letters already tried there. If a letter is in it, skip that letter.

The picture below runs this on `aba`. The brace shows the choices for the place being filled. Watch the last step, where the second `a` comes up again.

<figure data-figure="once-each"></figure>

### Why nothing is lost

Skipping the last `a` is safe because the first `a` was already tried in that place. Every letter after the last `a` also comes after the first one. So the first one's branch already holds every text the last one could start.

No text comes up twice either. Each place tries a letter once, so there is only one path to each text.

The set belongs to one place, not to the whole search. In `zz`, the second `z` fills a new place after the first. One set for the whole search would skip it and lose `zz`.

### Looking only one letter back

A tempting shortcut compares a letter with the one right before it in `s`. That works when equal letters are neighbours. In `aba` they are not, as the picture below shows.

<figure data-figure="slips-in"></figure>

Sorting `s` first would make equal letters neighbours, but it changes which subsequences exist. The order of the letters matters here.

### Why the sort is still needed

The search finds `aba` before `aa`, because it goes down a branch before it tries the next letter. So sort the texts at the end.

### Cost

When every letter is different there are 2^n texts, and building one copies up to `n` letters. The sort costs the most: about n × 2^n comparisons of up to `n` letters each. So the time is O(n² × 2^n), the same limit as before. The gain is that repeats are never built.

The answer takes O(n × 2^n) space. The open calls go at most `n` deep.
