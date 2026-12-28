## Count by distance, then sort

There are two jobs here. First find the people exactly `level` friendships away, then count what they watched. The first job is the hard one, because the same person can be reached in several ways.

### Find each person's distance

Take two steps through the friendships, and you may end up on someone who is also your direct friend. They are 1 away, not 2. The shortest chain decides.

So give every person a distance: the fewest friendships between them and you. You have 0 and your friends have 1. To get every distance right the first time, give them out in order: everyone at 1, then everyone at 2, and so on.

A queue keeps that order. It is a line where the first to join is the first to leave. Take the person at the front and look at their friends. A friend with no distance gets the front person's distance plus 1 and joins the back. A friend who already has a distance keeps it.

We can also stop early. When the person taken is already at `level`, anyone new behind them is too far away, so we don't look at their friends.

The picture below runs this on the fourth example, where `level` is 2. Watch person 2 when person 1 is taken. The two are friends, but person 2 already has a 1 and never gets a 2.

<figure data-figure="spread"></figure>

This walk, ring by ring outward from a start, is called breadth-first search, or BFS.

### Count the videos and sort

Now go through the people and use only those whose distance is exactly `level`. Turn each person's list into a set first. A set holds each name once, so a video listed twice by one person still adds only 1.

<figure data-figure="tally"></figure>

Then sort the videos by two keys: the count first, and the name when counts are equal. In the example, Boats comes before Cats by name, but it has the higher count, so it goes last.

### Why the first distance is right

People leave the queue nearest first. Taking a person at distance `d` only adds people at `d + 1`, behind everyone already waiting. So when someone first gets `d + 1`, everyone taken later is at `d` or more. None of them can offer a shorter chain.

### The near miss

It is tempting to skip the distances. Take `level` steps, each time moving to every friend of everyone in the group. The picture below runs that on the same example.

<figure data-figure="walk-back"></figure>

A step can go back the way it came, or across to another friend of yours. The smallest test for this is three people who are all friends with each other, with `level` 2. Nobody is exactly 2 away, so the answer is empty, but this version counts all three people. Remembering who already has a distance is what prevents it.

### Cost

Let `n` be the number of people, `m` the number of friendships, and `t` the number of video listings at the chosen distance. The walk takes each person from the queue at most once, and looks at each friendship at most twice, once from each end. Counting reads each listing once. Sorting at most `t` different videos takes O(t log t). The total time is O(n + m + t log t).

The distances and the queue take O(n) space, and the counts take O(t). That is O(n + t).
