## Try every filling in dictionary order

The clues overlap, so one letter can sit in hundreds of windows. A letter that suits one clue may break another.

Start with the `T` clues, because they leave no choice. Each one fixes its whole window to `str2`. Call those letters pinned. If a clue wants a different letter where one is already pinned, no word exists. With `str1 = "TT"` and `str2 = "ab"`, the middle letter would have to be both `b` and `a`.

Every other letter is free. Fill the free letters with `a`s and `b`s, in dictionary order, and check the `F` windows each time. The first word that passes is the answer. Two letters are enough: the next approach finds the smallest word of all, and never writes a third one in a free place.

The picture below runs this on the fourth example. Blue places are pinned. Watch the red window move as the words grow.

<figure data-figure="fillings"></figure>

It is correct, but `f` free letters have `2^f` fillings. Each check costs up to `n × m` letter comparisons. That is O(2^f × n × m) time and O(n + m) space. With 10,000 clues, it may never finish.

## Break each matching window at its last free letter

The failed words tell us more than "try the next one". When an `F` window spells `str2`, one of its free letters has to change. So which one?

Suppose we change the first free letter. The picture below does that, with the right answer above the word.

<figure data-figure="too-early"></figure>

The window is broken, but the word now starts with `b`. In dictionary order the leftmost difference decides, so a change should sit as far right as it can.

So start with every free letter at `a` and scan the clues from left to right. When an `F` window spells `str2`, turn its last free letter into `b`. That is the smallest letter that differs from the `a` there. Changing only free letters keeps every `T` clue true. This is a greedy algorithm: it makes the best local choice and never takes it back.

In the picture below, orange marks each changed letter. Notice the second clue: the first change already broke its window too.

<figure data-figure="break-last"></figure>

If a matching `F` window has no free letter, nothing can break it, so return an empty string. That happens with `str1 = "TFT"` and `str2 = "aa"`.

### Why no smaller word works

A smaller word would have an `a` at some place where we wrote `b`, with the same letters before it. After that place, the rest of the window is pinned. So the window would spell `str2` again, and its `F` clue would fail.

### Why one scan is enough

Could a new `b` make an earlier window spell `str2`? If the `b` is the last letter of its window, earlier windows don't reach it.

Otherwise the letters after it are pinned, so a `T` window starts right after it. Then `str2` is one block repeated, and the block ends at the changed letter. Any stretch of `str2` as long as the block has the same letters as the block, perhaps in another order. An earlier window that matched now would hold such a stretch with one `a` swapped for a `b`. The letters can't be the same, so it can't match.

### Cost

Each of the `n` clues reads at most `m` letters a few times. That is O(n × m) time, about 5 million letters at the limits. The word and its pinned marks take O(n + m) space.
