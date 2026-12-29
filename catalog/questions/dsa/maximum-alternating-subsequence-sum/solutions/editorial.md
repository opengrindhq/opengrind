## Try every choice

Whether a number helps or hurts depends on how many numbers you kept before it. So you can't judge a number by its size alone.

The simplest way is to try every choice. Start with nothing kept, which scores 0. Then extend each choice with every number that comes later, adding and taking away by turns.

The picture below does this for `2, 6, 1`. Each circle is one choice with its score, and the line into it names its last pick. Watch what the 6 does: it hurts as a second pick and wins as a first.

<figure data-figure="choices"></figure>

It is correct, because every choice grows from a shorter one. But each extra number doubles the count of choices, so this takes O(2ⁿ) time. With 100,000 numbers it never finishes. The recursion goes as deep as the list is long, so it needs O(n) space.

The picture also shows the waste. Once the 6 has been read, keeping only the 2 and keeping only the 6 are in the same position. Both have one pick, so both must take their next pick away. The 6 is 4 ahead, and whatever comes next changes both scores by the same amount. The lower one can never catch up, so it can be dropped.

## Track two running best scores

What a choice can still gain depends on one thing: whether its next pick is added or taken away. So after each number, only two scores matter:

- **even:** the best score with an even count of picks. The next pick is added.
- **odd:** the best score with an odd count of picks. The next pick is taken away.

A new number `x` is skipped or picked. Picking it moves a choice to the other kind:

- **even** stays, or becomes `odd - x` if that is higher.
- **odd** stays, or becomes `even + x` if that is higher.

Before any number, nothing is kept, so `even` is 0. No choice has an odd count yet, so `odd` starts at minus infinity.

The picture below runs this on `4, 6, 3, 2, 8`. Watch how the 6 replaces the 4, and how the 2 replaces the 3. Nobody had to look ahead: a better number simply wins when it arrives.

<figure data-figure="two-scores"></figure>

Keeping the best result for each of a few situations, one item at a time, is called dynamic programming.

### Why it is correct

Every choice has an even or an odd count of picks. For each number, both ways to reach each kind are compared: skip it, or pick it. They start from scores that are already the best of their kind. A dropped choice was behind another of its own kind, and would have stayed behind.

Skipping matters. If you only try neighbouring numbers, `nums = [6, 2, 2, 6]` gives 6. The answer is 10, from `6 - 2 + 6` with one 2 skipped. If you keep every number, `nums = [2, 6, 1]` gives -3, but the 6 alone gives 6.

The best choice always ends on a pick that was added. If the last pick was taken away, dropping it would raise the score. So the answer is `odd`, and comparing it with `even` is only a safety check.

### Cost

Each number takes two sums and two comparisons, so this is O(n) time. Only two scores are kept, so it is O(1) extra space. The score can come close to 5 billion, so use a 64-bit integer where the language needs one.
