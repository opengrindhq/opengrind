## Look back for the first visit

A number in the row doesn't say whether the person is arriving or leaving. We have to work that out before we can touch a computer.

The simplest way is to look back. If the same number appears earlier in the row, this is its second visit, so the person is leaving. If it doesn't, they are arriving.

We also keep a list of who holds a computer. An arrival joins the list if it has fewer than `k` people. Otherwise we count them as turned away. A departure leaves the list, if it was on it.

The picture below walks the fourth example, with two computers. The shaded numbers are the ones each visit is checked against, and an earlier match turns orange.

<figure data-figure="look-back"></figure>

The answer is right, but the checks grow along the row. A new number must be checked against everything before it. With 200,000 visits, that can reach 10 billion checks.

Finding a person in the list costs up to `k` more. So this takes O(n²) time and O(n) space, where `n` is the length of `arr`.

## Track who holds a computer

Looking back asks one question: has this number come before? We can remember the answer instead of searching for it. A hash set keeps a group of values and says at once whether a value is in it.

We keep two of them:

- `arrived` holds every number seen so far. A number missing from it is arriving.
- `seated` holds the people who have a computer now. Its size is the number of busy computers.

An arrival joins `seated` if its size is below `k`. Otherwise the person is turned away, and the count goes up by one. A departure removes the person from `seated`, and removing someone who isn't there does nothing.

In the picture below, watch 8 and then 3. Both are turned away, and both come back to leave. The busy count doesn't move either time.

<figure data-figure="track-seated"></figure>

### Why it's correct

After every visit, `seated` holds exactly the people with a computer. Only an arrival with room adds someone, and only that person's own departure removes them. So its size is always the true busy count, and each arrival gets the right decision.

### Why a count alone fails

It is tempting to keep only the number of busy computers: up at an arrival, down at a departure. The picture below runs that on the same row.

<figure data-figure="count-only"></figure>

The first mistake comes when 8 leaves. It never had a computer, but the count drops to 1. People 5 and 1 still hold both computers, yet 3 is let in. The code returns 1 instead of 2.

A count works only if each departure first asks whether that person had a computer. That is the question `seated` answers.

### Cost

Each visit does a few hash set operations, and each takes constant time on average. So the whole row takes O(n) time. The sets hold at most one entry per person, which is O(n) space.
