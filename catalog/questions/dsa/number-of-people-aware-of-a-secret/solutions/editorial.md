## Add up the groups that tell, every day

The crowd can double every day, so we can't follow each person. But we don't need to. Everyone who hears the secret on the same day waits, tells and forgets on the same days.

So make them one group and store only its size. Let `learned[day]` be the number of people who first hear the secret on that day.

Who tells on day `t`? A group that heard it on day `d` tells from `d + delay` to `d + forget - 1`. Turn that around: on day `t`, the telling groups heard it on days `t - forget + 1` to `t - delay`. Each person in them tells one new person. So the sizes of those groups add up to `learned[t]`.

The picture below runs this with `n = 7`, `delay = 2` and `forget = 5`. Read it one column at a time. The blue boxes in a column add up to the green one below them.

<figure data-figure="add-groups"></figure>

After day `n`, a group still holds the secret if it heard it on one of the last `forget` days. That includes groups still waiting to tell. Here the answer is 1 + 1 + 2 + 2 + 4 = 10.

This is dynamic programming: each day's number is built from the numbers of earlier days. Each day adds up at most `forget - delay` groups. That is O(n × (forget - delay)) time and O(n) space. With `n` at most 1,000 it is fast enough, but most of the additions repeat. Look along any row: the same size is added again on every day the group tells.

## Running totals over the window of sharers

Ask two questions about day `t` instead of adding up groups. How many people have waited long enough to tell? How many of those have already forgotten?

Both answers are counts of everyone who heard the secret up to some day. Call that count `prefix[day]`. Then:

- `prefix[t - delay]` people are ready: they heard it at least `delay` days ago.
- `prefix[t - forget]` people have forgotten: they heard it at least `forget` days ago.

Since `forget` is larger than `delay`, everyone who has forgotten was once ready. So the people who tell today are ready less forgotten, one subtraction.

The picture below runs the same example. Watch the arrows under the lower row. One points at the people who are ready. From day 6 a second one points at those who have forgotten. Those two boxes give the new number, however many blue boxes lie above.

<figure data-figure="ready-less-forgotten"></figure>

A running total like `prefix` is called a prefix sum. The difference of two of them is the sum of everything in between.

### Why it is correct

The arrows point at earlier days, so their counts are finished when we read them. If `t - delay` is below 1, nobody is ready and the day adds 0. If `t - forget` is below 1, nobody has forgotten, so we subtract 0.

The answer uses the same subtraction, but without the wait. Everyone who ever heard the secret is `prefix[n]`. Those who have forgotten it are `prefix[n - forget]`.

The easy mistake is to let people tell on the day they forget. With `n = 3`, `delay = 1` and `forget = 2`, that gives 3. The first person has forgotten by day 3 and must stay silent, so the answer is 2.

The modulo brings one more trap. A count is stored after the modulo, so the larger count can be the smaller number. In C++, Java and JavaScript the subtraction can then go below zero. Add the modulus before taking the remainder.

### Cost

Each day takes one subtraction and one addition, so this is O(n) time. The two rows take O(n) space.
