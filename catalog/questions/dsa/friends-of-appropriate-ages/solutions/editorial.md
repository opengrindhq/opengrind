## Check every pair of people

The rules compare two people, so the answer seems to need a look at every two people. With a big crowd, that is a lot of looking.

Start there anyway. Take each person as the asker, with age `x`. Their limit is half of `x`, plus 7. Then go through everyone else and count the ages `y` that are above the limit and not above `x`.

The third rule never changes the answer. If `y` is over 100 and `x` is under 100, then `y` is older, and the second rule has already stopped it.

The picture below runs this on the first example. Each row is an asker, each column a person asked. Compare the two rows of any repeated age.

<figure data-figure="every-pair"></figure>

No pair is skipped, so the count is right. But 20,000 people make about 400 million pairs. That is O(n²) time and O(1) space, which is too slow.

## Count people per age, then add up allowed ages

The rows of two people aged 18 say the same thing. They have the same limit and may ask the same ages. So the answer depends only on how many people have each age, and there are just 120 ages.

First, count them. The picture below keeps one tally for each age.

<figure data-figure="tally"></figure>

Now take one age `x` at a time, for all its people at once. If `y` is a different age that `x` may ask, every person of age `x` asks every person of age `y`. That is `count[x] × count[y]` requests in one multiplication.

When `y` is the same age, each person asks everyone in the group but themselves. That is `count[x] × (count[x] - 1)`.

The picture below runs it. The tinted stretch is the range of ages `x` may ask, and the grid holds the requests from one age to another. Watch the range move right as the asker gets older.

<figure data-figure="by-age"></figure>

One cell now stands for a whole block of the first grid. The two 20s asking the two 18s took four cells there and take one here. For 20,000 people, 400 million cells become at most 120 × 120 = 14,400.

This is counting by value: keep a tally for each value when there are few values and many items.

### Why nothing is missed

Every request goes from one age to one age, so it lands in exactly one cell of the small grid. The cell counts all of them, since the rules read nothing but the two ages. Only a request to oneself has to come off, and that can happen only where both ages are equal.

Two slips are common. The first is letting in an age exactly at the limit. On `ages = [34, 24]` the limit is 24, so the answer is 0, but that mistake returns 1.

The second is taking off the self-request when the age can't ask itself at all. On `ages = [14, 14, 14]` nobody may ask anybody. Subtract inside the allowed range only, or the total falls below 0.

The code rounds the limit down. An asker of 25 has a limit of 19.5, and a whole age is above 19.5 exactly when it is above 19.

### Cost

Counting reads each person once, which is O(n). The two loops over ages do at most 14,400 steps, however many people there are. So the time is O(n), and the 121 tallies are O(1) space.
