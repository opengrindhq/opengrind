## Write out every text

The screen shows what was typed, but not where the mistake was. Any run of equal letters could be the one with extra copies.

Dana made at most one mistake. So every possible text is either the screen text, or the screen text with one run made shorter. We can write them all down.

Take one run at a time. Cut one letter from it, then two, and so on. Stop while one letter is left, because at least one was meant.

The picture below does this for `hheeelo`. Watch how many texts each run gives.

<figure data-figure="write-out"></figure>

No text is written twice. Two texts from the same run have different lengths. Two texts from different runs are shorter in different places.

There can be up to `n` texts, each up to `n` letters long. Writing them takes O(n²) time, and keeping them takes O(n²) space. But the question asks only how many there are.

## Count the repeats in a row

Look at what each run gave. The two h's gave one shorter text, and the three e's gave two. A run of `L` letters gives `L - 1`, one for each letter after its first.

A letter that is not the first of its run is easy to spot: it matches the letter before it. So each such letter stands for exactly one shorter text. We start `count` at 1 for the screen text, and add 1 for every match.

The picture below runs this on the same word. Each green letter turns one more text green.

<figure data-figure="count-matches"></figure>

### Why it's correct

Every run is counted on its own, and the results are added. Adding is right because only one run can be shortened at a time. Multiplying the choices would allow a mistake in every run. For `ppoo` that gives 4, but the answer is 3, since `po` would need two mistakes.

Two other shortcuts go wrong:

- **One text for each long run.** In `aaaabbbbcccc`, each run can lose one, two or three letters. Counting one per run gives 4, but the answer is 10.
- **Every letter that appears again.** In `xyzxyz`, the second `x` comes after a `z`, so it was typed on purpose. Counting repeats anywhere gives 4, but the answer is 1.

### Cost

The loop compares each letter with the one before it, once. That is O(n) time. Only `count` and the position are kept, so it is O(1) space.
