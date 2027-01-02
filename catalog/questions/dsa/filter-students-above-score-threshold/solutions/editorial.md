## Delete the students who miss out

Checking one score is easy. The harder part is taking students out of a list without losing track of the others.

Start with the most direct way. Copy each name with its score into one list, then walk along it from the front. When a score is not above 80, delete that student. The names left are the answer.

The picture below runs this on the fourth example. Blue is the place being checked. Orange marks each student who has to move because of a deletion.

<figure data-figure="deletions"></figure>

Two students were deleted, and each deletion moved everyone after them. With 100,000 students who all miss out, that is about 5 billion moves. So the worst case is O(n²) time. The copy takes O(n) space.

There is a trap here too. After a deletion, the next student slides into the place we just checked, so we must check that place again. The picture below runs a version that moves on every time.

<figure data-figure="skipped"></figure>

It hands back `ivo`, who scored exactly 80. That score was never checked. The test `falling-scores` catches the same mistake.

## Collect the students who make it

Both problems come from changing the list we are reading. So change nothing. **Start an empty list, and copy each name that belongs in the answer.** Nobody moves, so each student is still at their own place when we get there.

The name and the score of one student share a place. One position `i` is enough to read both: check `scores[i]`, then copy `names[i]`.

Watch the students in the picture below. Each one gets a single mark, green or crossed out, and no box ever moves.

<figure data-figure="collect"></figure>

Going through a list once and keeping the items that pass a check is called filtering. Many languages have a short form for it, and it does this same loop.

### Why it's correct

Every student is checked exactly once. A name joins `kept` only when its score is above 80, so nobody is missed and nobody is let in by mistake. Names are added at the end, in the order we read them, so the input's order is kept.

Be careful at the edge. "Above 80" means `score > 80`. Writing `score >= 80` lets in a student with exactly 80. The test `single-at-80` catches that: one student, `kim`, with 80. The answer is an empty list.

An empty input needs no special case. The loop never runs, and `kept` is still empty.

### Cost

Each student takes one comparison and at most one copy, so this is O(n) time. The new list can hold all `n` names, so it is O(n) space.
