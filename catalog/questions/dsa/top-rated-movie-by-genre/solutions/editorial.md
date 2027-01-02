## One pass, one leader

The highest rating alone does not settle this question. Several movies can share it, and then the title decides.

The plain way is to check each movie against every other one and return the movie that nothing beats. With 100,000 movies that can take about 10 billion comparisons. Most of them are wasted, because they keep asking about movies that have already lost.

**A movie that loses once can never be the answer, because the movie that beat it is still in the list.** So only one movie is worth remembering: the leader, the winner among the movies read so far. Each new movie is compared with the leader and with nothing else. That takes 99,999 comparisons at most.

The first movie starts as the leader. Then read the others in order:

- **Higher rating.** The new movie takes the lead.
- **Same rating.** It takes the lead only if its title comes first in dictionary order.
- **Lower rating.** It loses, whatever its title is.

The code keeps the leader in two variables, one for its title and one for its rating. Both change together.

The picture below runs this on the first example. Watch the blue bar: only a bar at least as long can take the lead.

<figure data-figure="one-pass"></figure>

In the third example every rating is the same. Now the titles decide every step.

<figure data-figure="equal-ratings"></figure>

### Why it is correct

After each step, the leader wins among all the movies read so far. That holds at the start, when only one movie is read. Each later movie either beats the leader or loses to it, by the same rule the question uses. Movies that lost earlier stay beaten, because a new leader beats the old one and everything the old one beat.

If a movie has the same title and the same rating as the leader, either one gives the same answer.

### Comparing two titles

Compare the titles one character at a time. The first place where they differ decides, and the smaller character code comes first. Two cases are easy to get wrong.

<figure data-figure="which-first"></figure>

The normal string comparison in all four languages follows this rule. Changing the titles to lowercase first breaks it: on `capital-first` that returns `apple` instead of `Banana`.

### Where a near-miss breaks

**Only a higher rating may win.** Then the first of several tied movies always stays. On `first-max-trap` this returns `Zebra Crossing` instead of `Apple Orchard`. The picture shows the same mistake on the third example.

<figure data-figure="only-higher"></figure>

**Starting from nothing.** If the leader starts as an empty title with rating 0, a movie rated 0 only ties with it. The empty title comes first, so it stays. On `lone-zero` this returns an empty title. Start from the first movie instead.

### Cost

Each movie is read once. A title has at most 30 characters, so comparing two titles takes a small, fixed amount of work. That makes the time O(n). We can't skip a movie, because the one we skip could be the answer. Only the leader is kept, so the extra space is O(1).
