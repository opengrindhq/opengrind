## Count every window

The best run could start anywhere, so every run has to be compared. The hard part is doing that without reading the same letters again and again.

Call each run of `k` letters a window. The simplest method goes to each start position and counts the vowels in the `k` letters from there. It keeps the largest count.

The picture below does this for `education` with `k = 4`. The grid has one row for each window. Watch how much of it turns orange: those letters were already read for the window before.

<figure data-figure="every-window"></figure>

This is correct, because no window is skipped. But there are `n - k + 1` windows, and each one costs `k` letters. That is O(n · k) time and O(1) space. With 100,000 letters and `k = 50,000`, it reads about 2.5 billion letters.

## Slide one letter at a time

Look at two neighbouring rows of that grid, `educ` and `duca`. They share `duc`. The only differences are the `e` that is gone and the `a` that is new.

So the new count comes from the old one. Add 1 if the letter that enters is a vowel. Take off 1 if the letter that leaves is a vowel. The shared letters stay counted, and nobody reads them again.

The picture below runs this on the same word. In each row after the first, only one letter is blue, the new one. Watch what happens when a vowel replaces a vowel: the count doesn't move.

<figure data-figure="slide"></figure>

### Why it is correct

The count starts right, because the first window is read in full. Each move makes exactly the two changes that turn one window into the next, so it stays right. The loop runs until the last letter has entered, so every window is compared with the best.

This method is called a sliding window, here one of fixed size.

### Where it goes wrong

The usual mistakes are at the two ends. The picture below stops its loop one letter early, on `bbbaei` with `k = 3`. The best window, `aei`, is the one it never reaches.

<figure data-figure="stops-early"></figure>

The opposite slip is starting the best at 0 and comparing only inside the loop. Then the first window is never compared. On `aeibcd` with `k = 3` that returns 2, but the answer is 3. When `k` is the whole length, the loop never runs at all, and it returns 0.

The third mistake is adding letters without removing any. On `education` the count climbs to 5, though a window has only 4 letters.

### Cost

The first window costs `k` letters. Each of the other `n - k` windows costs two checks, one letter in and one letter out. That is O(n) time, whatever `k` is. We keep only the count and the best, so the extra space is O(1).
