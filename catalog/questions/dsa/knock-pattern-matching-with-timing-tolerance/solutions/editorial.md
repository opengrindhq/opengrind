## One pass over the gaps

The pattern stores gaps, but the attempt gives knock times. We can't match one against the other until both are gaps.

The plain way is two passes. First subtract each knock time from the next one, and write all the knock gaps in a new list. Then walk that list beside the pattern. This is correct and fast, at O(n) time. Its only waste is the new list, which takes O(n) extra space.

We don't need the list. A knock gap is used once, against the stored gap in the same place, and then never again. So measure it, check it and move on. That saves the extra space, and the time stays O(n).

### Count first

A pattern of `n` gaps needs exactly `n + 1` knocks. With any other count, some gap has no partner. The picture below shows the third example.

<figure data-figure="count-first"></figure>

Without this check, a loop over the pattern never sees the extra knock. On `too-many-knocks` the pattern is `[50]` and the knocks are `[0, 50, 100]`. The one stored gap matches, so that version returns `unlock`. The answer is `deny`.

### Then walk the pairs

For each place, work out the knock gap, then how much it is off from the stored gap. Too long and too short both count, so drop the sign with `abs`. The picture below runs this on the first example. Watch the "off by" row fill in.

<figure data-figure="unlock-walk"></figure>

The next picture keeps the same knocks and lowers the tolerance from 30 to 20. Watch what the second pair does to the answer.

<figure data-figure="deny-walk"></figure>

### Why it is correct

The count check gives every knock gap exactly one partner. The attempt matches only when every pair holds. So one failed pair is enough to deny, and we can stop there. On `late-drift` the third of four pairs fails, and the fourth is never checked. If the walk reaches the end, every pair was checked and held, so we can unlock.

Off by exactly the tolerance still holds. That is why the code denies on `>` and not on `>=`.

### Too short is wrong too

Leaving out `abs` is an easy slip. The picture below shows what it does to a pattern of `[100]`, knocks at 0 and 50, and a tolerance of 10.

<figure data-figure="one-sided"></figure>

### Measure gaps, not times

Another slip adds the pattern up into knock times, here 0, 200 and 500, and checks each knock against those. In the second example the knocks are 0, 215 and 490. They are off by 0, 15 and 10, all within 20, so that version unlocks. But the second knock came late and the third came early. The gap between them is 275, off by 25, so the answer is `deny`.

### Cost

There is one step for each stored gap, and each step takes constant work, so this is O(n) time. It can't be faster in the worst case, because an unread pair could be the one that fails. Only one knock gap and how much it is off are kept, so it is O(1) space.
