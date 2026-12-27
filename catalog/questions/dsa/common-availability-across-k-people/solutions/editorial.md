## Check the start of every stretch

One person's list is easy to read. The hard part is that a moment works only when all K people are free at once, and there are up to a billion moments to try.

Most of them don't need trying. Take a moment that works and slide it back in time. Nobody drops out until it reaches the start of someone's stretch. So if any moment works, some start works too.

That gives a simple plan. For each start, count the people who are free then, and stop if the count is K. A person counts once, even when two of their stretches cover that moment.

The picture below runs this on the fourth example, where Ana, Ben and Cara are the three people. Watch the count under the clock.

<figure data-figure="each-start"></figure>

With T stretches in all, there are T starts, and each count can look at all T stretches. That is O(T²) time, with O(T) space for the list of starts. For 100,000 stretches it is up to 10 billion looks, which is too slow. Each start counts everyone again from nothing, though few people have come or gone since the last one.

## Count free people at each event

So don't count again. Keep one number, how many people are free, and update it as time moves on. It goes up by one when a stretch starts, and down by one just after a stretch ends. We call each change an event.

Two things have to be right before we count.

- **One person must add at most one.** Two overlapping stretches of the same person would add two. So sort each person's stretches by start and join the ones that overlap.
- **An end is still free time.** A stretch from 2 to 3 includes 3. So its −1 goes at 4, one moment after the end.

The picture below does this for one person at a time. Watch what happens to Cara's first two stretches.

<figure data-figure="to-changes"></figure>

Now sort all the events by time and walk through them, adding each change to the count. This is called a sweep line: a marker moves along the clock and stops only where something changes. If the count reaches K, the answer is true.

<figure data-figure="walk"></figure>

### Why it is correct

After joining, a person has at most one stretch open at any moment. So a count of K can only mean K different people. In the other direction, if a common moment exists, some start works too. The count is K once the events at that start are done.

At a shared time, the −1 must go first. On `[[1, 3], [4, 5]]`, both a −1 and a +1 fall at 4. Taking the +1 first would show a count of 2, though the first person was gone after 3. The code gets this order for free, because it sorts pairs of time and change, and −1 is less than +1.

### Two ways to get it wrong

Skip the joining, and one person can pass for two. The picture below shows it on `[[0, 5, 3, 8], [10, 10]]`.

<figure data-figure="counted-twice"></figure>

Put the −1 on the end itself, and people who share only that moment never meet. The picture below shows it on `[[1, 3], [3, 5]]`.

<figure data-figure="gone-too-soon"></figure>

### Cost

Sorting each person's stretches, then all the events, takes O(T log T) time. Joining and walking look at each item once, which adds O(T). The joined stretches and the events take O(T) space.
