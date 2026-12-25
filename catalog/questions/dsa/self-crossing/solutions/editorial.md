## Walk every metre

A new leg could run into any leg walked before it. We don't know which one, so the simplest check is to remember every point.

Walk the path one metre at a time. Before keeping a new point, ask whether it is kept already. If it is, the path has met itself.

The picture below runs this on the third example. Watch the last step: the walker comes back to a blue point of the first leg.

<figure data-figure="every-metre"></figure>

This never misses a meeting. Every length is a whole number, so two legs can only meet at a whole-number point, and the walk stops on all of them.

But the work grows with the lengths, not with the number of legs. Call the total length `S`. The walk takes O(S) time and O(S) space. With legs growing from 1 to 100,000, the path never meets itself and `S` is about 5 billion.

## Check each leg against the few legs before it

The path always turns left. So the legs just behind the walker stand like walls around everything older.

That leaves only three legs a new leg can meet first: the ones three, four and five back. The leg one back is the one just walked, two back is the one before it, and so on.

Which of them stands ahead depends on how long the leg one back was. The picture below shows it, from low to high.

<figure data-figure="walls-ahead"></figure>

So each new leg needs a few comparisons of lengths:

- **Three back.** It stands ahead when the leg one back is no longer than it. It is as far away as the leg two back is long.
- **Four back.** It is on the same line when the legs one back and three back are equal. Its near end is `two back − four back` away.
- **Five back.** It is that same distance away, if that isn't negative. It stands ahead when the leg one back is no longer than the leg three back, and the legs one back and five back together are at least as long as it.

If the new leg is at least as long as the distance, the path meets itself. "At least" matters, because a touch counts.

Now run it. The path below winds outward, turns inward, and then meets the leg three back. At each step, look for what stands ahead of the orange leg.

<figure data-figure="turning-in"></figure>

The next path comes back to its own start. The leg it meets is four back, on the same line.

<figure data-figure="same-line"></figure>

The last one is the easiest to miss. The new leg is too short for the leg three back, but the leg five back is nearer.

<figure data-figure="from-outside"></figure>

### Why nothing is missed

Take the first leg that meets the path. Before it, the path was clean, so it had one of two shapes.

While the path winds outward, everything older lies inside the legs three, four and five back. A new leg would have to meet one of those first.

Once a leg stops short, the path has turned inward. The walker is then shut in by the last few legs, with nothing older in the space left. The next leg can only meet one of them.

Leave out the leg five back, and `distance = [4, 2, 7, 5, 4, 4]` returns `false`. The answer is `true`.

### Cost

Each leg takes a few comparisons, so `n` legs take O(n) time. Only a handful of lengths are kept, so it is O(1) space.
