## Try every plan

Each night has only two choices. But the hour you wake at is also the hour the next night starts from. So one hour less tonight moves every wake-up after it.

The simplest way is to try every plan. Each night, try both sleeps and go on from each wake hour. When a plan has all its nights, count its good wake-ups.

The picture below does this for a day of 8 hours with `sleeps = [4, 5, 6]`, where hours 4 and 5 are good. Each step fills in one plan.

<figure data-figure="every-plan"></figure>

It is correct, because no plan is skipped. But each night doubles the plans. With `n` nights there are 2ⁿ of them, and each takes up to `n` steps to count. That is O(n · 2ⁿ) time, far too slow for 200 nights. The plan being tried takes O(n) space.

## Best count for each wake hour

A tempting shortcut is to decide one night at a time. Take whichever sleep wakes at a good hour. If both do, or neither does, take the full sleep.

<figure data-figure="rule-of-thumb"></figure>

The rule misses, because two hours that look the same tonight lead to different hours tomorrow. So the wake hour matters, and we can't settle on one too early.

But nothing else about the past matters. In the list of plans, four were at hour 0 after two nights. The picture below takes two of them, one with a good wake-up and one without.

<figure data-figure="same-hour"></figure>

**Two plans at the same hour have the same choices from then on, so the one with more good wake-ups stays ahead.** The other can be forgotten. That leaves one count for each hour, however many plans there are.

Now go through the nights. Before the first, the only plan is at hour 0, with a count of 0. No plan is at any other hour, and the code marks those with −1.

Each night starts a new, empty row. From every hour that has a plan, try both sleeps. Go round the day if needed, and add 1 if the new hour is good. If another plan is already there, keep the larger count.

Watch hour 0 in the second night, where a 1 replaces a 0. In the third night, watch the 2 at hour 5 hold.

<figure data-figure="hour-counts"></figure>

After the last night, the answer is the largest count in the row: 2. This is dynamic programming: each night needs only the row from the night before.

### Why it's correct

After each night, every hour holds the largest count of any plan that ends there. A plan that ends at an hour came from some hour the night before. Swapping its earlier nights for the best plan at that hour can't lower its count. We try every such hour with both sleeps, so the best one is found.

Three slips break this:

- **Starting every hour at 0.** That claims you could begin the first night anywhere. With `hours = 7`, `sleeps = [2]` and good hours 3 to 6, the code returns 1. From hour 0 you can only reach 2 or 1, so the answer is 0.
- **Reading and writing the same row.** One night's sleep is then added again and again. On that same single night the code returns 4.
- **Writing the new count without comparing.** In the picture's example, the last night writes 1 over the 2 at hour 5. The code then returns 1.

### Cost

Each night looks at every hour once and tries two sleeps from it. That is O(n · hours) time, about 400,000 tries at the largest sizes. Only two rows are stored, so the space is O(hours).
